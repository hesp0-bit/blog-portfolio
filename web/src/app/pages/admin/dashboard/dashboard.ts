import { Component, inject, OnInit, signal } from '@angular/core';
import { Auth } from '../../../services/auth';
import { Router, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { PostApi } from '../../../services/post-api';
import { Post } from '../../../models/post';

@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-dashboard',
  styleUrl: './dashboard.css',
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit{
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);
  private readonly postApi = inject(PostApi);

  protected readonly posts = signal<Post[]>([]);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.postApi.getPosts().subscribe(posts => this.posts.set(posts));
  }

  deletePost(post: Post): void {
    if (!confirm(`Borrar "${post.title}"? Esta acción no se puede deshacer.`)) {
      return;
    }

    this.postApi.deletePost(post.id).subscribe({
      next: () => this.posts.update(list => list.filter(p => p.id !== post.id)),
      error: () => this.error.set('No se pudo borrar el post.'),
    });
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/']);
  }
}
