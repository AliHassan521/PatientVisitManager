import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { User } from '../../models/user.model';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  template: `
<<<<<<< HEAD
    <nav class="navbar navbar-expand-lg navbar-dark bg-primary">
      <div class="container">
        <a class="navbar-brand" routerLink="/dashboard">Patient Visit Manager</a>
        @if (currentUser) {
          <div class="navbar-nav ms-auto">
            @if (['Admin', 'Receptionist'].includes(currentUser.role)) {
              <a class="nav-link" routerLink="/dashboard/patients" routerLinkActive="active">Patients</a>
              <a class="nav-link" routerLink="/dashboard/doctors" routerLinkActive="active">Doctors</a>
            }
            @if (['Admin', 'Doctor'].includes(currentUser.role)) {
              <a class="nav-link" routerLink="/dashboard/visits" routerLinkActive="active">Visits</a>
            }
            @if (['Admin', 'Receptionist'].includes(currentUser.role)) {
              <a class="nav-link" routerLink="/dashboard/fees" routerLinkActive="active">Fees</a>
            }
            @if (currentUser.role === 'Admin') {
              <a class="nav-link" routerLink="/dashboard/activity-logs" routerLinkActive="active">Activity Logs</a>
            }
            <div class="nav-item dropdown">
              <a class="nav-link dropdown-toggle" role="button" data-bs-toggle="dropdown">
                {{ currentUser.username }}
              </a>
              <div class="dropdown-menu dropdown-menu-end">
                <a class="dropdown-item" routerLink="/dashboard/profile">Profile</a>
                <div class="dropdown-divider"></div>
                <a class="dropdown-item text-danger" href="#" (click)="logout($event)">Logout</a>
              </div>
            </div>
          </div>
        }
      </div>
    </nav>

    <div class="container mt-4">
      @if (errorMessage) {
        <div class="alert alert-danger alert-dismissible fade show" role="alert">
          {{ errorMessage }}
          <button type="button" class="btn-close" (click)="errorMessage = ''"></button>
        </div>
      }
=======
    <nav class="navbar">
      <div class="container d-flex justify-content-between align-items-center">
        <a class="navbar-brand" href="#">Patient Visit Manager</a>
        <ul class="navbar-nav d-flex align-items-center">
          <li><a routerLink="/dashboard/patients" routerLinkActive="active">Patients</a></li>
          <li><a routerLink="/dashboard/doctors" routerLinkActive="active">Doctors</a></li>
          <li><a routerLink="/dashboard/visits" routerLinkActive="active">Visits</a></li>
          <li><a routerLink="/dashboard/fees" routerLinkActive="active">Fees</a></li>
          @if (currentUser()?.role === 'Admin') {
            <li><a routerLink="/dashboard/activity-logs" routerLinkActive="active">Activity Logs</a></li>
          }
          <li><a routerLink="/dashboard/profile" routerLinkActive="active">Profile</a></li>
          <li><button class="btn btn-warning" (click)="logout()">Logout</button></li>
        </ul>
      </div>
    </nav>

    <div class="container">
      <div class="card">
        <h2>Welcome, {{ currentUser()?.username }}!</h2>
        <p>Role: {{ currentUser()?.role }}</p>
      </div>
>>>>>>> 446fbab8e9dfd89e6fd659d014af28f794b25269
      
      <router-outlet></router-outlet>
    </div>
  `,
  styles: [`
    .navbar {
      margin-bottom: 2rem;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    .nav-link {
      padding: 0.5rem 1rem;
      color: white !important;
      opacity: 0.9;
    }
    .nav-link:hover {
      opacity: 1;
    }
    .nav-link.active {
      opacity: 1;
      font-weight: bold;
    }
    .dropdown-menu {
      margin-top: 0.5rem;
    }
  `]
})
export class DashboardComponent implements OnInit, OnDestroy {
  currentUser: User | null = null;
  errorMessage = '';
  private userSubscription: Subscription;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {
    this.userSubscription = this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      if (!user) {
        this.router.navigate(['/login']);
      }
    });
  }

  ngOnInit(): void {
    if (!this.currentUser) {
      this.router.navigate(['/login']);
    }
  }

  ngOnDestroy(): void {
    if (this.userSubscription) {
      this.userSubscription.unsubscribe();
    }
  }

  logout(event?: Event): void {
    if (event) {
      event.preventDefault();
    }
    this.authService.logout();
  }
}
