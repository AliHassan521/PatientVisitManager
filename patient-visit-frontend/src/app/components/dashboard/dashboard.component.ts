import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <nav class="navbar">
      <div class="container d-flex justify-content-between align-items-center">
        <a class="navbar-brand" href="#">Patient Visit Manager</a>
        <ul class="navbar-nav d-flex align-items-center">
          <li><a routerLink="/dashboard/patients" routerLinkActive="active">Patients</a></li>
          <li><a routerLink="/dashboard/doctors" routerLinkActive="active">Doctors</a></li>
          <li><a routerLink="/dashboard/visits" routerLinkActive="active">Visits</a></li>
          <li><a routerLink="/dashboard/fees" routerLinkActive="active">Fees</a></li>
          @if (currentUser?.role === 'Admin') {
            <li><a routerLink="/dashboard/activity-logs" routerLinkActive="active">Activity Logs</a></li>
          }
          <li><a routerLink="/dashboard/profile" routerLinkActive="active">Profile</a></li>
          <li><button class="btn btn-warning" (click)="logout()">Logout</button></li>
        </ul>
      </div>
    </nav>

    <div class="container">
      <div class="card">
        <h2>Welcome, {{ currentUser?.username }}!</h2>
        <p>Role: {{ currentUser?.role }}</p>
      </div>
      
      <router-outlet></router-outlet>
    </div>
  `
})
export class DashboardComponent {
  currentUser: User | null = null;

  constructor(private authService: AuthService) {
    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
    });
  }

  logout(): void {
    this.authService.logout();
    // The auth guard will handle redirecting to login
  }
}
