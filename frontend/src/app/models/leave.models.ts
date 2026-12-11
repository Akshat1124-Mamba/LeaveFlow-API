export type UserRole = 'Employee' | 'Manager' | 'Admin';
export type LeaveType = 'Casual' | 'Sick' | 'Earned';
export type LeaveStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled';

export interface AuthResponse {
  token: string;
  expiresAtUtc: string;
  userId: number;
  fullName: string;
  email: string;
  role: UserRole;
}

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveType: LeaveType;
  startDate: string;
  endDate: string;
  reason: string;
  status: LeaveStatus;
  reviewedById?: number;
  reviewedByName?: string;
  reviewerComment?: string;
  createdAtUtc: string;
  updatedAtUtc?: string;
}

export interface CreateLeaveRequest {
  leaveType: LeaveType;
  startDate: string;
  endDate: string;
  reason: string;
}

export interface LeaveDecision {
  approve: boolean;
  comment?: string;
}

export interface AuditLog {
  id: number;
  entityName: string;
  entityId: number;
  action: string;
  oldValue?: string;
  newValue?: string;
  performedByUserId: number;
  performedByName: string;
  timestampUtc: string;
}
