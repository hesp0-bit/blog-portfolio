import { Post } from './../../models/post';
import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { PostApi } from '../../services/post-api';
import { RouterLink } from '@angular/router';

@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-post-list',
  styleUrl: './post-list.css',
  templateUrl: './post-list.html',
})
export class PostList implements OnInit {
  private readonly postApi = inject(PostApi);
  protected readonly posts = signal<Post[]>([]);

  ngOnInit(): void {
    this.postApi.getPosts().subscribe(posts => this.posts.set(posts))
  }
}
