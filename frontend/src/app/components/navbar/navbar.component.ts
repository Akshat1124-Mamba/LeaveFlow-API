import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  template: `
    <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4" *ngIf="auth.currentUser() as user">
      <div class="container">
        <a class="navbar-brand fw-semibold" routerLink="/dashboard">LeaveFlow</a>
        <div class="navbar-nav me-auto">
          <a class="nav-link" routerLink="/dashboard" routerLinkActive="active">My Leaves</a>
          <a class="nav-link" *ngIf="auth.hasRole('Manager', 'Admin')" routerLink="/approvals" routerLinkActive="active">
            Pending Approvals
          </a>
          <a class="nav-link" *ngIf="auth.hasRole('Admin')" routerLink="/audit-logs" routerLinkActive="active">
            Audit Logs
          </a>
        </div>
        <div class="d-flex align-items-center gap-3 text-light">
          <span class="small">
            {{ user.fullName }} <span class="badge bg-secondary ms-1">{{ user.role }}</span>
          </span>
          <button class="btn btn-outline-light btn-sm" (click)="auth.logout()">Logout</button>
        </div>
      </div>
    </nav>
  `
})
export class NavbarComponent {
  constructor(public auth: AuthService) {}
}
