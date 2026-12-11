import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LeaveService } from '../../services/leave.service';
import { AuditLog } from '../../models/leave.models';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container">
      <div class="card p-3">
        <h5 class="mb-3">System Audit Logs</h5>
        <div class="alert alert-danger py-2 small" *ngIf="error()">{{ error() }}</div>

        <div class="table-responsive" *ngIf="logs().length > 0; else emptyLogs">
          <table class="table table-sm table-striped align-middle mb-0">
            <thead class="table-light">
              <tr>
                <th>Timestamp (UTC)</th>
                <th>Entity</th>
                <th>Action</th>
                <th>Transition</th>
                <th>Performed By</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let log of logs()">
                <td class="small">{{ log.timestampUtc | date: 'medium' }}</td>
                <td class="small">{{ log.entityName }} #{{ log.entityId }}</td>
                <td><span class="badge bg-info text-dark">{{ log.action }}</span></td>
                <td class="small">{{ log.oldValue || 'None' }} &rarr; {{ log.newValue || 'None' }}</td>
                <td class="small">{{ log.performedByName }}</td>
              </tr>
            </tbody>
          </table>
        </div>

        <ng-template #emptyLogs>
          <p class="text-muted mb-0">No audit entries recorded yet.</p>
        </ng-template>
      </div>
    </div>
  `
})
export class AuditLogsComponent implements OnInit {
  readonly logs = signal<AuditLog[]>([]);
  readonly error = signal<string | null>(null);

  constructor(private leaveService: LeaveService) {}

  ngOnInit(): void {
    this.leaveService.getAuditLogs().subscribe({
      next: (data) => this.logs.set(data),
      error: () => this.error.set('Failed to load audit logs.')
    });
  }
}
