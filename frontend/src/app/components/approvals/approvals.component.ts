import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LeaveService } from '../../services/leave.service';
import { LeaveRequest } from '../../models/leave.models';

@Component({
  selector: 'app-approvals',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container">
      <div class="card p-3">
        <h5 class="mb-3">Pending Team Approvals</h5>
        <div class="alert alert-danger py-2 small" *ngIf="error()">{{ error() }}</div>

        <div class="table-responsive" *ngIf="pending().length > 0; else noPending">
          <table class="table table-hover align-middle mb-0">
            <thead class="table-light">
              <tr>
                <th>Employee</th>
                <th>Type</th>
                <th>Dates</th>
                <th>Reason</th>
                <th>Reviewer Comment</th>
                <th class="text-end">Action</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let item of pending()">
                <td class="fw-medium">{{ item.employeeName }}</td>
                <td>{{ item.leaveType }}</td>
                <td class="small">{{ item.startDate }} to {{ item.endDate }}</td>
                <td class="small">{{ item.reason }}</td>
                <td>
                  <input
                    class="form-control form-control-sm"
                    placeholder="Comment (required to reject)"
                    [(ngModel)]="comments[item.id]" />
                </td>
                <td class="text-end text-nowrap">
                  <button class="btn btn-success btn-sm me-2" (click)="decide(item.id, true)">Approve</button>
                  <button class="btn btn-danger btn-sm" (click)="decide(item.id, false)">Reject</button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <ng-template #noPending>
          <p class="text-muted mb-0">No pending leave requests awaiting your review.</p>
        </ng-template>
      </div>
    </div>
  `
})
export class ApprovalsComponent implements OnInit {
  readonly pending = signal<LeaveRequest[]>([]);
  readonly error = signal<string | null>(null);
  comments: Record<number, string> = {};

  constructor(private leaveService: LeaveService) {}

  ngOnInit(): void {
    this.loadPending();
  }

  loadPending(): void {
    this.leaveService.getPendingApprovals().subscribe({
      next: (data) => this.pending.set(data),
      error: () => this.error.set('Failed to load pending approvals.')
    });
  }

  decide(id: number, approve: boolean): void {
    this.error.set(null);
    this.leaveService
      .decideLeave(id, { approve, comment: this.comments[id] })
      .subscribe({
        next: () => this.loadPending(),
        error: (err) => this.error.set(err?.error?.detail || 'Failed to update leave request.')
      });
  }
}
