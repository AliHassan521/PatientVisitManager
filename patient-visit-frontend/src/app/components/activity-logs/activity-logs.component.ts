import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivityLogService } from '../../services/activity-log.service';
import { ActivityLog } from '../../models/activity-log.model';

@Component({
  selector: 'app-activity-logs',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="card">
      <h2>Activity Logs</h2>

      @if (errorMessage) {
        <div class="alert alert-danger">
          {{ errorMessage }}
        </div>
      }

      @if (isLoading) {
        <div class="loading">
          <div class="spinner"></div>
          <p>Loading activity logs...</p>
        </div>
      }

      @if (!isLoading && logs.length === 0) {
        <div class="text-center">
          <p>No activity logs found.</p>
        </div>
      }

      @if (!isLoading && logs.length > 0) {
        <table class="table">
          <thead>
            <tr>
              <th>ID</th>
              <th>User</th>
              <th>Action</th>
              <th>Timestamp</th>
              <th>Details</th>
            </tr>
          </thead>
          <tbody>
            @for (log of logs; track log.logId) {
              <tr>
                <td>{{ log.logId }}</td>
                <td>{{ log.username || 'Unknown' }}</td>
                <td>{{ log.action }}</td>
                <td>{{ log.timestamp | date:'short' }}</td>
                <td>{{ log.details }}</td>
              </tr>
            }
          </tbody>
        </table>
      }
    </div>
  `
})
export class ActivityLogsComponent implements OnInit {
  logs: ActivityLog[] = [];
  isLoading = false;
  errorMessage = '';

  constructor(private activityLogService: ActivityLogService) {}

  ngOnInit(): void {
    this.loadLogs();
  }

  loadLogs(): void {
    this.isLoading = true;
    this.activityLogService.getAllLogs().subscribe({
      next: (data) => {
        this.logs = data;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = 'Failed to load activity logs';
        this.isLoading = false;
      }
    });
  }
}
