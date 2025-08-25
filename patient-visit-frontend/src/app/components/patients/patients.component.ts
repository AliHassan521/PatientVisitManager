import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { PatientService } from '../../services/patient.service';
import { Patient, CreatePatientDto, UpdatePatientDto } from '../../models/patient.model';

@Component({
  selector: 'app-patients',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="card">
      <div class="d-flex justify-content-between align-items-center mb-3">
        <h2>Patients Management</h2>
        <button class="btn btn-primary" (click)="showAddForm()">Add New Patient</button>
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
          <p>Loading patients...</p>
        </div>
      }

      @if (!isLoading && patients.length === 0) {
        <div class="text-center">
          <p>No patients found.</p>
        </div>
      }

      @if (!isLoading && patients.length > 0) {
        <table class="table">
          <thead>
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Date of Birth</th>
              <th>Gender</th>
              <th>Phone</th>
              <th>Email</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (patient of patients; track patient.patientId) {
              <tr>
                <td>{{ patient.patientId }}</td>
                <td>{{ patient.firstName }} {{ patient.lastName }}</td>
                <td>{{ patient.dateOfBirth | date:'shortDate' }}</td>
                <td>{{ patient.gender }}</td>
                <td>{{ patient.phone }}</td>
                <td>{{ patient.email }}</td>
                <td>
                  <button class="btn btn-warning btn-sm" (click)="editPatient(patient)">Edit</button>
                  <button class="btn btn-danger btn-sm" (click)="deletePatient(patient.patientId)">Delete</button>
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
                  Edit Patient
                } @else {
                  Add New Patient
                }
              </h3>
              <span class="close" (click)="closeModal()">&times;</span>
            </div>
            
            <form [formGroup]="patientForm" (ngSubmit)="onSubmit()">
              <div class="form-group">
                <label for="firstName">First Name</label>
                <input type="text" id="firstName" formControlName="firstName" class="form-control">
                @if (patientForm.get('firstName')?.invalid && patientForm.get('firstName')?.touched) {
                  <div class="error-message">First name is required</div>
                }
              </div>
              
              <div class="form-group">
                <label for="lastName">Last Name</label>
                <input type="text" id="lastName" formControlName="lastName" class="form-control">
                @if (patientForm.get('lastName')?.invalid && patientForm.get('lastName')?.touched) {
                  <div class="error-message">Last name is required</div>
                }
              </div>
              
              <div class="form-group">
                <label for="dateOfBirth">Date of Birth</label>
                <input type="date" id="dateOfBirth" formControlName="dateOfBirth" class="form-control">
              </div>
              
              <div class="form-group">
                <label for="gender">Gender</label>
                <select id="gender" formControlName="gender" class="form-control">
                  <option value="">Select Gender</option>
                  <option value="Male">Male</option>
                  <option value="Female">Female</option>
                  <option value="Other">Other</option>
                </select>
              </div>
              
              <div class="form-group">
                <label for="phone">Phone</label>
                <input type="tel" id="phone" formControlName="phone" class="form-control">
              </div>
              
              <div class="form-group">
                <label for="email">Email</label>
                <input type="email" id="email" formControlName="email" class="form-control">
              </div>
              
              <div class="form-group">
                <label for="address">Address</label>
                <textarea id="address" formControlName="address" class="form-control" rows="3"></textarea>
              </div>
              
              <div class="modal-footer">
                <button type="button" class="btn btn-secondary" (click)="closeModal()">Cancel</button>
                <button type="submit" class="btn btn-primary" [disabled]="isSubmitting || patientForm.invalid">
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
export class PatientsComponent implements OnInit {
  patients: Patient[] = [];
  isLoading = false;
  showModal = false;
  isEditing = false;
  isSubmitting = false;
  successMessage = '';
  errorMessage = '';

  patientForm: FormGroup;
  editingPatientId: number | null = null;

  constructor(
    private patientService: PatientService,
    private fb: FormBuilder
  ) {
    this.patientForm = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      dateOfBirth: [''],
      gender: [''],
      phone: [''],
      email: [''],
      address: ['']
    });
  }

  ngOnInit(): void {
    this.loadPatients();
  }

  loadPatients(): void {
    this.isLoading = true;
    this.patientService.getAllPatients().subscribe({
      next: (data) => {
        this.patients = data;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = 'Failed to load patients';
        this.isLoading = false;
      }
    });
  }

  showAddForm(): void {
    this.isEditing = false;
    this.editingPatientId = null;
    this.resetForm();
    this.showModal = true;
  }

  editPatient(patient: Patient): void {
    this.isEditing = true;
    this.editingPatientId = patient.patientId;
    this.patientForm.patchValue({
      firstName: patient.firstName,
      lastName: patient.lastName,
      dateOfBirth: patient.dateOfBirth,
      gender: patient.gender,
      phone: patient.phone,
      email: patient.email,
      address: patient.address
    });
    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.resetForm();
  }

  resetForm(): void {
    this.patientForm.reset();
  }

  onSubmit(): void {
    if (this.patientForm.invalid) {
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    const formValue = this.patientForm.value;

    if (this.isEditing && this.editingPatientId) {
      const updateData: UpdatePatientDto = {
        ...formValue,
        patientId: this.editingPatientId
      };

      this.patientService.updatePatient(this.editingPatientId, updateData).subscribe({
        next: () => {
          this.successMessage = 'Patient updated successfully';
          this.closeModal();
          this.loadPatients();
          this.isSubmitting = false;
        },
        error: (error) => {
          this.errorMessage = 'Failed to update patient';
          this.isSubmitting = false;
        }
      });
    } else {
      const createData: CreatePatientDto = { ...formValue };

      this.patientService.createPatient(createData).subscribe({
        next: () => {
          this.successMessage = 'Patient created successfully';
          this.closeModal();
          this.loadPatients();
          this.isSubmitting = false;
        },
        error: (error) => {
          this.errorMessage = 'Failed to create patient';
          this.isSubmitting = false;
        }
      });
    }
  }

  deletePatient(patientId: number): void {
    if (confirm('Are you sure you want to delete this patient?')) {
      this.patientService.deletePatient(patientId).subscribe({
        next: () => {
          this.successMessage = 'Patient deleted successfully';
          this.loadPatients();
        },
        error: (error) => {
          this.errorMessage = 'Failed to delete patient';
        }
      });
    }
  }
}
