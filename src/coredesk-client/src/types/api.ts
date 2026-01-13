// Enums
export enum AssetType {
  Laptop = 0,
  Monitor = 1,
  Phone = 2,
  Tablet = 3,
  Keyboard = 4,
  Mouse = 5,
  Headset = 6,
  Other = 7
}

export enum AssetStatus {
  Available = 0,
  Assigned = 1,
  Maintenance = 2,
  Retired = 3
}

export enum LeaveType {
  Vacation = 0,
  Sick = 1,
  Personal = 2,
  Maternity = 3,
  Paternity = 4,
  Unpaid = 5
}

export enum LeaveStatus {
  Pending = 0,
  Approved = 1,
  Rejected = 2,
  Cancelled = 3
}

// DTOs
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: UserInfo;
}

export interface UserInfo {
  id: string;
  email: string;
  fullName: string;
  department?: string;
  roles: string[];
}

export interface AssetDto {
  id: number;
  name: string;
  serialNumber: string;
  type: AssetType;
  status: AssetStatus;
  assignedToId?: string;
  assignedToName?: string;
  assignedDate?: string;
}

export interface LeaveRequestDto {
  id: number;
  employeeId: string;
  employeeName: string;
  startDate: string;
  endDate: string;
  type: LeaveType;
  status: LeaveStatus;
  reason?: string;
  reviewedById?: string;
  reviewedByName?: string;
  reviewedAt?: string;
}

export interface CreateLeaveRequest {
  startDate: string;
  endDate: string;
  type: LeaveType;
  reason?: string;
}

export interface LeaveBalanceDto {
  totalDays: number;
  usedDays: number;
  remainingDays: number;
}

export interface EmployeeDto {
  id: string;
  email: string;
  fullName: string;
  department?: string;
  managerId?: string;
  managerName?: string;
  hireDate: string;
}

export interface NotificationDto {
  id: number;
  title: string;
  message: string;
  createdAt: string;
  isRead: boolean;
}

export interface BroadcastRequest {
  title: string;
  message: string;
}

export interface AssignAssetRequest {
  employeeId: string;
}

// Helper functions
export function getAssetTypeName(type: AssetType): string {
  return AssetType[type];
}

export function getAssetStatusName(status: AssetStatus): string {
  return AssetStatus[status];
}

export function getLeaveTypeName(type: LeaveType): string {
  return LeaveType[type];
}

export function getLeaveStatusName(status: LeaveStatus): string {
  return LeaveStatus[status];
}
