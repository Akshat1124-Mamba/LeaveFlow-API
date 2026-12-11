import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LeaveService } from '../../services/leave.service';
import { LeaveRequest, LeaveType } from '../../models/leave.models';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container">
      <div class="row g-4">
        <div class="col-lg-4">
          <div class="card p-3">
            <h5 class="mb-3">Apply for Leave</h5>
            <div class="alert alert-danger py-2 small" *ngIf="error()">{{ error() }}</div>
            <div class="alert alert-success py-2 small" *ngIf="success()">{{ success() }}</div>

            <form (ngSubmit)="submit()">
              <div class="mb-3">
                <label class="form-label">Leave Type</label>
                <select class="form-select" [(ngModel)]="leaveType" name="leaveType">
                  <option value="Casual">Casual</option>
                  <option value="Sick">Sick</option>
                  <option value="Earned">Earned</option>
                </select>
              </div>
              <div class="mb-3">
                <label class="form-label">Start Date</label>
                <input class="form-control" type="date" [(ngModel)]="startDate" name="startDate" required />
              </div>
              <div class="mb-3">
                <label class="form-label">End Date</label>
                <input class="form-control" type="date" [(ngModel)]="endDate" name="endDate" required />
              </div>
              <div class="mb-3">
                <label class="form-label">Reason</label>
                <textarea class="form-control" rows="3" [(ngModel)]="reason" name="reason" required></textarea>
              </div>
              <button class="btn btn-primary w-100" [disabled]="submitting()">
                {{ submitting() ? 'Submitting...' : 'Submit Request' }}
              </button>
            </form>
          </div>
        </div>

        <div class="col-lg-8">
          <div class="card p-3">
            <h5 class="mb-3">My Leave Requests</h5>
            <div class="table-responsive" *ngIf="leaves().length > 0; else emptyState">
              <table class="table table-hover align-middle mb-0">
                <thead class="table-light">
                  <tr>
                    <th>Type</th>
                    <th>Dates</th>
                    <th>Reason</th>
                    <th>Status</th>
                    <th>Reviewer</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let item of leaves()">
                    <td>{{ item.leaveType }}</td>
                    <td class="small">{{ item.startDate }} to {{ item.endDate }}</td>
                    <td class="small">{{ item.reason }}</td>
                    <td>
                      <span class="badge" [ngClass]="badgeClass(item.status)">{{ item.status }}</span>
                    </td>
                    <td class="small text-muted">
                      {{ item.reviewedByName || '-' }}
                      <div *ngIf="item.reviewerComment">{{ item.reviewerComment }}</div>
                    </td>
                    <td class="text-end">
                      <button
                        *ngIf="item.status === 'Pending'"
                        class="btn btn-outline-danger btn-sm"
                        (click)="cancel(item.id)">
                        Cancel
                      </button>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
            <ng-template #emptyState>
              <p class="text-muted mb-0">No leave requests submitted yet.</p>
            </ng-template>
          </div>
        </div>
      </div>
    </div>
  `
})
export class EmployeeDashboardComponent implements OnInit {
  leaveType: LeaveType = 'Casual';
  startDate = '';
  endDate = '';
  reason = '';

  readonly leaves = signal<LeaveRequest[]>([]);
  readonly submitting = signal(false);
  readonly error = signal<string | null>(null);
  readonly success = signal<string | null>(null);

  constructor(private leaveService: LeaveService) {}

  ngOnInit(): void {
    this.loadLeaves();
  }

  loadLeaves(): void {
    this.leaveService.getMyLeaves().subscribe({
      next: (data) => this.leaves.set(data),
      error: () => this.error.set('Failed to load leave requests.')
    });
  }

  submit(): void {
    this.submitting.set(true);
    this.error.set(null);
    this.success.set(null);

    this.leaveService
      .submitLeave({
        leaveType: this.leaveType,
        startDate: this.startDate,
        endDate: this.endDate,
        reason: this.reason
      })
      .subscribe({
        next: () => {
          this.submitting.set(false);
          this.success.set('Leave request submitted.');
          this.reason = '';
          this.loadLeaves();
        },
        error: (err) => {
          this.submitting.set(false);
          this.error.set(err?.error?.detail || 'Could not submit leave request.');
        }
      });
  }

  cancel(id: number): void {
    this.leaveService.cancelLeave(id).subscribe({
      next: () => this.loadLeaves(),
      error: (err) => this.error.set(err?.error?.detail || 'Could not cancel request.')
    });
  }

  badgeClass(status: string): string {
    switch (status) {
      case 'Approved': return 'bg-success';
      case 'Rejected': return 'bg-danger';
      case 'Cancelled': return 'bg-secondary';
      default: return 'bg-warning text-dark';
    }
  }
}
