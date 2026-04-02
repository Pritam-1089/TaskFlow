import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-navbar',
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav class="navbar">
      <a routerLink="/dashboard" class="brand">TaskFlow</a>
      @if (auth.isLoggedIn()) {
        <div class="nav-links">
          <a routerLink="/dashboard" routerLinkActive="active">Dashboard</a>
          <a routerLink="/projects" routerLinkActive="active">Projects</a>
        </div>
        <div class="nav-right">
          <span class="user-name">{{ auth.user()?.fullName }}</span>
          <button class="btn-logout" (click)="auth.logout()">Logout</button>
        </div>
      } @else {
        <div class="nav-right">
          <a routerLink="/login" class="btn-link">Login</a>
          <a routerLink="/register" class="btn-primary-sm">Register</a>
        </div>
      }
    </nav>
  `,
  styles: [`
    .navbar {
      display: flex; align-items: center; padding: 0 24px; height: 56px;
      background: #1a1a2e; color: #fff; gap: 32px;
    }
    .brand { font-size: 20px; font-weight: 700; color: #7c3aed; text-decoration: none; }
    .nav-links { display: flex; gap: 16px; }
    .nav-links a { color: #94a3b8; text-decoration: none; font-size: 14px; padding: 6px 12px; border-radius: 6px; }
    .nav-links a.active, .nav-links a:hover { color: #fff; background: rgba(124,58,237,0.2); }
    .nav-right { margin-left: auto; display: flex; align-items: center; gap: 12px; }
    .user-name { font-size: 14px; color: #94a3b8; }
    .btn-logout { background: none; border: 1px solid #475569; color: #94a3b8; padding: 6px 14px; border-radius: 6px; cursor: pointer; font-size: 13px; }
    .btn-logout:hover { border-color: #ef4444; color: #ef4444; }
    .btn-link { color: #94a3b8; text-decoration: none; font-size: 14px; }
    .btn-primary-sm { background: #7c3aed; color: #fff; padding: 6px 16px; border-radius: 6px; text-decoration: none; font-size: 13px; }
  `]
})
export class NavbarComponent {
  constructor(public auth: AuthService) {}
}
