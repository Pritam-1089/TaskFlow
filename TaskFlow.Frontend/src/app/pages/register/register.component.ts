import { Component, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink],
  template: `
    <div class="auth-page">
      <div class="auth-card">
        <h2>Create Account</h2>
        <p class="subtitle">Get started with TaskFlow</p>
        @if (error) { <div class="error">{{ error }}</div> }
        <form (ngSubmit)="onSubmit()">
          <label>Full Name</label>
          <input type="text" [(ngModel)]="fullName" name="fullName" placeholder="John Doe" required />
          <label>Email</label>
          <input type="email" [(ngModel)]="email" name="email" placeholder="you@example.com" required />
          <label>Password</label>
          <input type="password" [(ngModel)]="password" name="password" placeholder="Min 6 characters" required />
          <button type="submit" [disabled]="loading">{{ loading ? 'Creating...' : 'Create Account' }}</button>
        </form>
        <p class="footer-text">Already have an account? <a routerLink="/login">Sign In</a></p>
      </div>
    </div>
  `,
  styles: [`
    .auth-page { display: flex; justify-content: center; align-items: center; min-height: 80vh; }
    .auth-card { background: #fff; padding: 40px; border-radius: 12px; box-shadow: 0 4px 24px rgba(0,0,0,0.08); width: 100%; max-width: 400px; }
    h2 { margin: 0 0 4px; font-size: 24px; color: #1a1a2e; }
    .subtitle { color: #64748b; margin: 0 0 24px; font-size: 14px; }
    .error { background: #fef2f2; color: #dc2626; padding: 10px 14px; border-radius: 8px; margin-bottom: 16px; font-size: 14px; }
    label { display: block; font-size: 13px; font-weight: 600; color: #374151; margin-bottom: 6px; }
    input { width: 100%; padding: 10px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; margin-bottom: 16px; box-sizing: border-box; }
    input:focus { outline: none; border-color: #7c3aed; box-shadow: 0 0 0 3px rgba(124,58,237,0.1); }
    button { width: 100%; padding: 12px; background: #7c3aed; color: #fff; border: none; border-radius: 8px; font-size: 15px; font-weight: 600; cursor: pointer; }
    button:hover { background: #6d28d9; }
    button:disabled { opacity: 0.7; cursor: not-allowed; }
    .footer-text { text-align: center; margin-top: 20px; font-size: 14px; color: #64748b; }
    .footer-text a { color: #7c3aed; text-decoration: none; font-weight: 600; }
  `]
})
export class RegisterComponent {
  fullName = ''; email = ''; password = ''; error = ''; loading = false;

  constructor(private auth: AuthService, private router: Router, private cdr: ChangeDetectorRef) {}

  onSubmit() {
    this.loading = true; this.error = '';
    this.auth.register(this.fullName, this.email, this.password).subscribe({
      next: () => { this.router.navigate(['/dashboard']); },
      error: (err) => { this.error = err.error?.message || 'Registration failed.'; this.loading = false; this.cdr.markForCheck(); }
    });
  }
}
