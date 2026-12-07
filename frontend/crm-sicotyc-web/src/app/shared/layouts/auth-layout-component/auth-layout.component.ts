import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize, switchMap } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-auth-layout-component',
  imports: [ReactiveFormsModule],
  templateUrl: './auth-layout.component.html',
  styleUrl: './auth-layout.component.scss',
})
export class AuthLayoutComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  submit() {
    if (this.busy()) return;
    this.form.markAllAsTouched();
    if (this.form.invalid) return;
    this.busy.set(true);
    this.error.set('');
    const { email, password } = this.form.getRawValue();
    this.auth.login(email.trim(), password).pipe(
      switchMap(() => this.auth.me()), finalize(() => this.busy.set(false)),
    ).subscribe({
      next: () => { void this.router.navigateByUrl('/dashboard'); },
      error: (error: HttpErrorResponse) => {
        this.auth.clear();
        this.error.set(error.status === 0 ? 'No se pudo conectar con el servidor.'
          : error.status === 401 ? 'Correo o contraseña incorrectos.'
          : error.error?.detail || 'No se pudo iniciar sesión. Intente nuevamente.');
      },
    });
  }
}
