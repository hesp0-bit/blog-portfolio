import { Routes } from '@angular/router';
import { PostList } from './pages/post-list/post-list';
import { PostDetail } from './pages/post-detail/post-detail';
import { Login } from './pages/admin/login/login';

export const routes: Routes = [
  {path: '', component: PostList},
  {path: 'blog/:slug', component: PostDetail},
  {path: 'admin/login', component: Login},
];
