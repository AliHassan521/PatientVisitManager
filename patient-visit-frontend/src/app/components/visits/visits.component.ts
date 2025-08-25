import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { VisitService } from '../../services/visit.service';
import { PatientService } from '../../services/patient.service';
import { DoctorService } from '../../services/doctor.service';
import { Visit, CreateVisitDto, UpdateVisitDto } from '../../models/visit.model';
import { Patient } from '../../models/patient.model';
import { Doctor } from '../../models/doctor.model';

@Component({
  selector: 'app-visits',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="card">
      <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>Visits Management</h2>
        <button class="btn btn-primary" (click)="showAddForm()">Add New Visit</button>
      </div>

      @if (successMessage) {
        <div class="alert alert-success">
          {{ successMessage }}
        </div>
      }

      @if (errorMessage) {
        <div class="alert alert-danger">
          {{ errorMessage }}
        </div>
      }

      @if (isLoading) {
        <div class="loading">
          <div class="spinner"></div>
          <p>Loading visits...</p>
        </div>
      }

      @if (!isLoading && visits.length === 0) {
        <div class="text-center">
          <p>No visits found.</p>
        </div>
      }

      @if (!isLoading && visits.length > 0) {
        <table class="table">
          <thead>
            <tr>
              <th>ID</th>
              <th>Patient</th>
              <th>Doctor</th>
              <th>Visit Date</th>
              <th>Status</th>
              <th>Notes</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (visit of visits; track visit.visitId) {
              <tr>
                <td>{{ visit.visitId }}</td>
                <td>{{ getPatientName(visit.patientId) }}</td>
                <td>{{ getDoctorName(visit.doctorId) }}</td>
                <td>{{ visit.visitDate | date:'short' }}</td>
                <td>{{ visit.status }}</td>
                <td>{{ visit.notes }}</td>
                <td>
                  <button class="btn btn-warning btn-sm" (click)="editVisit(visit)">Edit</button>
                  <button class="btn btn-danger btn-sm" (click)="deleteVisit(visit.visitId)">Delete</button>
                </td>
              </tr>
            }
          </tbody>
        </table>
      }

      <!-- Add/Edit Modal -->
      @if (showModal) {
        <div class="modal show">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">
                @if (isEditing) {
                  Edit Visit
                } @else {
                  Add New Visit
                }
              </h3>
              <span class="close" (click)="closeModal()">&times;</span>
            </div>
            
            <form [formGroup]="visitForm" (ngSubmit)="onSubmit()">
              <div class="form-group">
                <label for="patientId">Patient</label>
                <select id="patientId" formControlName="patientId" class="form-control">
                  <option value="">Select Patient</option>
                  @for (patient of patients; track patient.patientId) {
                    <option [value]="patient.patientId">
                      {{ patient.firstName }} {{ patient.lastName }}
                    </option>
                  }
                </select>
                @if (visitForm.get('patientId')?.invalid && visitForm.get('patientId')?.touched) {
                  <div class="error-message">Patient is required</div>
                }
              </div>
              
              <div class="form-group">
                <label for="doctorId">Doctor</label>
                <select id="doctorId" formControlName="doctorId" class="form-control">
                  <option value="">Select Doctor</option>
                  @for (doctor of doctors; track doctor.doctorId) {
                    <option [value]="doctor.doctorId">
                      {{ doctor.firstName }} {{ doctor.lastName }} - {{ doctor.specialty }}
                    </option>
                  }
                </select>
                @if (visitForm.get('doctorId')?.invalid && visitForm.get('doctorId')?.touched) {
                  <div class="error-message">Doctor is required</div>
                }
              </div>
              
              <div class="form-group">
                <label for="visitDate">Visit Date</label>
                <input type="datetime-local" id="visitDate" formControlName="visitDate" class="form-control">
                @if (visitForm.get('visitDate')?.invalid && visitForm.get('visitDate')?.touched) {
                  <div class="error-message">Visit date is required</div>
                }
              </div>
              
              <div class="form-group">
                <label for="status">Status</label>
                <select id="status" formControlName="status" class="form-control">
                  <option value="">Select Status</option>
                  <option value="Scheduled">Scheduled</option>
                  <option value="In Progress">In Progress</option>
                  <option value="Completed">Completed</option>
                  <option value="Cancelled">Cancelled</option>
                </select>
              </div>
              
              <div class="form-group">
                <label for="notes">Notes</label>
                <textarea id="notes" formControlName="notes" class="form-control" rows="3"></textarea>
              </div>
              
              <div class="modal-footer">
                <button type="button" class="btn btn-secondary" (click)="closeModal()">Cancel</button>
                <button type="submit" class="btn btn-primary" [disabled]="isSubmitting || visitForm.invalid">
                  @if (isSubmitting) {
                    Saving...
                  } @else {
                    Save
                  }
                </button>
              </div>
            </form>
          </div>
        </div>
      }
    </div>
  `
})
export class VisitsComponent implements OnInit {
  visits: Visit[] = [];
  patients: Patient[] = [];
  doctors: Doctor[] = [];
  isLoading = false;
  showModal = false;
  isEditing = false;
  isSubmitting = false;
  successMessage = '';
  errorMessage = '';

  visitForm: FormGroup;
  editingVisitId: number | null = null;

  constructor(
    private visitService: VisitService,
    private patientService: PatientService,
    private doctorService: DoctorService,
    private fb: FormBuilder
  ) {
    this.visitForm = this.fb.group({
      patientId: ['', Validators.required],
      doctorId: ['', Validators.required],
      visitDate: ['', Validators.required],
      status: [''],
      notes: ['']
    });
  }

  ngOnInit(): void {
    this.loadVisits();
    this.loadPatients();
    this.loadDoctors();
  }

  loadVisits(): void {
    this.isLoading = true;
    this.visitService.getAllVisits().subscribe({
      next: (data) => {
        this.visits = data;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = 'Failed to load visits';
        this.isLoading = false;
      }
    });
  }

  loadPatients(): void {
    this.patientService.getAllPatients().subscribe({
      next: (data) => {
        this.patients = data;
      },
      error: (error) => {
        console.error('Failed to load patients:', error);
      }
    });
  }

  loadDoctors(): void {
    this.doctorService.getAllDoctors().subscribe({
      next: (data) => {
        this.doctors = data;
      },
      error: (error) => {
        console.error('Failed to load doctors:', error);
      }
    });
  }

  getPatientName(patientId: number): string {
    const patient = this.patients.find(p => p.patientId === patientId);
    return patient ? `${patient.firstName} ${patient.lastName}` : 'Unknown';
  }

  getDoctorName(doctorId: number): string {
    const doctor = this.doctors.find(d => d.doctorId === doctorId);
    return doctor ? `${doctor.firstName} ${doctor.lastName}` : 'Unknown';
  }

  showAddForm(): void {
    this.isEditing = false;
    this.editingVisitId = null;
    this.resetForm();
    this.showModal = true;
  }

  editVisit(visit: Visit): void {
    this.isEditing = true;
    this.editingVisitId = visit.visitId;
    this.visitForm.patchValue({
      patientId: visit.patientId,
      doctorId: visit.doctorId,
      visitDate: visit.visitDate,
      status: visit.status,
      notes: visit.notes
    });
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.resetForm();
  }

  resetForm(): void {
    this.visitForm.reset();
  }

  onSubmit(): void {
    if (this.visitForm.invalid) {
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    const formValue = this.visitForm.value;

    if (this.isEditing && this.editingVisitId) {
      const updateData: UpdateVisitDto = {
        ...formValue,
        visitId: this.editingVisitId
      };

      this.visitService.updateVisit(this.editingVisitId, updateData).subscribe({
        next: () => {
          this.successMessage = 'Visit updated successfully';
          this.closeModal();
          this.loadVisits();
          this.isSubmitting = false;
        },
        error: (error) => {
          this.errorMessage = 'Failed to update visit';
          this.isSubmitting = false;
        }
      });
    } else {
      const createData: CreateVisitDto = { ...formValue };

      this.visitService.createVisit(createData).subscribe({
        next: () => {
          this.successMessage = 'Visit created successfully';
          this.closeModal();
          this.loadVisits();
          this.isSubmitting = false;
        },
        error: (error) => {
          this.errorMessage = 'Failed to create visit';
          this.isSubmitting = false;
        }
      });
    }
  }

  deleteVisit(visitId: number): void {
    if (confirm('Are you sure you want to delete this visit?')) {
      this.visitService.deleteVisit(visitId).subscribe({
        next: () => {
          this.successMessage = 'Visit deleted successfully';
          this.loadVisits();
        },
        error: (error) => {
          this.errorMessage = 'Failed to delete visit';
        }
      });
    }
  }
}
