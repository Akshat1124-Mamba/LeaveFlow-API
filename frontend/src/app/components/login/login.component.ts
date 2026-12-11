import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container py-5">
      <div class="row justify-content-center">
        <div class="col-md-5">
          <div class="card p-4">
            <h4 class="mb-1">{{ isRegister() ? 'Create Account' : 'Sign In to LeaveFlow' }}</h4>
            <p class="text-muted small mb-4">ASP.NET Core 8 + Angular 18 Leave Approval Portal</p>

            <div class="alert alert-danger py-2 small" *ngIf="error()">{{ error() }}</div>

            <form (ngSubmit)="submit()">
              <div class="mb-3" *ngIf="isRegister()">
                <label class="form-label">Full Name</label>
                <input class="form-control" [(ngModel)]="fullName" name="fullName" required />
              </div>
              <div class="mb-3">
                <label class="form-label">Email</label>
                <input class="form-control" type="email" [(ngModel)]="email" name="email" required />
              </div>
              <div class="mb-3">
                <label class="form-label">Password</label>
                <input class="form-control" type="password" [(ngModel)]="password" name="password" required />
              </div>
              <button class="btn btn-primary w-100" [disabled]="loading()">
                {{ loading() ? 'Please wait...' : (isRegister() ? 'Register' : 'Sign In') }}
              </button>
            </form>

            <div class="text-center mt-3">
              <button class="btn btn-link btn-sm" type="button" (click)="toggleMode()">
                {{ isRegister() ? 'Already have an account? Sign In' : 'Need an account? Register' }}
              </button>
            </div>

            <hr />
            <div class="small text-muted mb-2">Quick Demo Accounts:</div>
            <div class="d-flex gap-2 flex-wrap">
              <button class="btn btn-outline-secondary btn-sm" type="button" (click)="fillDemo('employee@leaveflow.local', 'Employee@123')">
                Employee
              </button>
              <button class="btn btn-outline-secondary btn-sm" type="button" (click)="fillDemo('manager@leaveflow.local', 'Manager@123')">
                Manager
              </button>
              <button class="btn btn-outline-secondary btn-sm" type="button" (click)="fillDemo('admin@leaveflow.local', 'Admin@123')">
                Admin
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  `
})
export class LoginComponent {
  fullName = '';
  email = '';
  password = '';
  readonly isRegister = signal(false);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  constructor(private auth: AuthService, private router: Router) {}

  toggleMode(): void {
    this.isRegister.update((v) => !v);
    this.error.set(null);
  }

  fillDemo(email: string, password: string): void {
    this.isRegister.set(false);
    this.email = email;
    this.password = password;
  }

  submit(): void {
    this.loading.set(true);
    this.error.set(null);

    const obs = this.isRegister()
      ? this.auth.register(this.fullName, this.email, this.password)
      : this.auth.login(this.email, this.password);

    obs.subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err?.error?.message || err?.error?.detail || 'Authentication failed.');
      }
    });
  }
}
