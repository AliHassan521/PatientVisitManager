import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { Doctor, CreateDoctorDto, UpdateDoctorDto } from '../models/doctor.model';

@Injectable({
  providedIn: 'root'
})
export class DoctorService {
  private apiUrl = 'http://localhost:5147/api/doctors';  // Changed from https to http

  constructor(private http: HttpClient) { }

  getAllDoctors(): Observable<Doctor[]> {
    return this.http.get<Doctor[]>(this.apiUrl).pipe(
      tap(doctors => console.log('Fetched doctors:', doctors)),
      catchError(this.handleError)
    );
  }

  getDoctorById(id: number): Observable<Doctor> {
    return this.http.get<Doctor>(`${this.apiUrl}/${id}`).pipe(
      tap(doctor => console.log('Fetched doctor:', doctor)),
      catchError(this.handleError)
    );
  }

  createDoctor(doctor: CreateDoctorDto): Observable<any> {
    return this.http.post(this.apiUrl, doctor).pipe(
      tap(response => console.log('Created doctor:', response)),
      catchError(this.handleError)
    );
  }

  updateDoctor(id: number, doctor: UpdateDoctorDto): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, doctor).pipe(
      tap(response => console.log('Updated doctor:', response)),
      catchError(this.handleError)
    );
  }

  deleteDoctor(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`).pipe(
      tap(response => console.log('Deleted doctor:', response)),
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse) {
    console.error('An error occurred:', error);
    let errorMessage = 'An error occurred. Please try again later.';
    
    if (error.status === 0) {
      errorMessage = 'Unable to connect to the server. Please check your connection.';
    } else if (error.status === 401) {
      errorMessage = 'Unauthorized. Please log in again.';
    } else if (error.status === 403) {
      errorMessage = 'You do not have permission to perform this action.';
    } else if (error.error?.message) {
      errorMessage = error.error.message;
    }

    return throwError(() => new Error(errorMessage));
  }
}


