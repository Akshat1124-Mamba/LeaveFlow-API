import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { AuditLog, CreateLeaveRequest, LeaveDecision, LeaveRequest } from '../models/leave.models';

@Injectable({ providedIn: 'root' })
export class LeaveService {
  private readonly baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getMyLeaves(page = 1, pageSize = 20) {
    return this.http.get<LeaveRequest[]>(`${this.baseUrl}/leaves/my?page=${page}&pageSize=${pageSize}`);
  }

  getPendingApprovals(page = 1, pageSize = 20) {
    return this.http.get<LeaveRequest[]>(`${this.baseUrl}/leaves/pending?page=${page}&pageSize=${pageSize}`);
  }

  submitLeave(payload: CreateLeaveRequest) {
    return this.http.post<LeaveRequest>(`${this.baseUrl}/leaves`, payload);
  }

  decideLeave(id: number, decision: LeaveDecision) {
    return this.http.patch<LeaveRequest>(`${this.baseUrl}/leaves/${id}/decision`, decision);
  }

  cancelLeave(id: number) {
    return this.http.delete<void>(`${this.baseUrl}/leaves/${id}`);
  }

  getAuditLogs(page = 1, pageSize = 50) {
    return this.http.get<AuditLog[]>(`${this.baseUrl}/audit-logs?page=${page}&pageSize=${pageSize}`);
  }
}
