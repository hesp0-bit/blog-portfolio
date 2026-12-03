import { DatePipe } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PostApi } from '../../services/post-api';
import { Post } from '../../models/post';

@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-post-detail',
  styleUrl: './post-detail.css',
  templateUrl: './post-detail.html',
})
export class PostDetail implements OnInit {
  private readonly postApi = inject(PostApi);

  readonly slug = input.required<string>();

  protected readonly post = signal<Post | null>(null);
  protected readonly notFound = signal(false);

  ngOnInit(): void {
    this.postApi.getPostBySlug(this.slug()).subscribe({
      next: post => this.post.set(post),
      error: () => this.notFound.set(true)
    });
  }
}
