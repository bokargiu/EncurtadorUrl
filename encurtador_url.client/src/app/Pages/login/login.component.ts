import { Component, EventEmitter, HostListener, Output, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../Services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  @Output() closed = new EventEmitter<void>();

  mode: 'login' | 'register' = 'login';

  nameOrEmail = '';
  name = '';
  email = '';
  password = '';
  confirmPassword = '';
  loading = false;
  error = '';

  private authService = inject(AuthService);

  setMode(mode: 'login' | 'register') {
    this.mode = mode;
    this.error = '';
    this.password = '';
    this.confirmPassword = '';
  }

  submitLogin() {
    this.loading = true;
    this.error = '';
    this.authService.login({ nameOrEmail: this.nameOrEmail, password: this.password }).subscribe({
      next: () => { this.loading = false; this.close(); },
      error: () => { this.loading = false; this.error = 'Usuário ou senha inválidos.'; }
    });
  }

  submitRegister() {
    if (this.password !== this.confirmPassword) {
      this.error = 'As senhas não coincidem.';
      return;
    }
    this.loading = true;
    this.error = '';
    this.authService.register({ name: this.name, email: this.email, password: this.password }).subscribe({
      next: () => { this.loading = false; this.close(); },
      error: (err: HttpErrorResponse) => {
        this.loading = false;
        this.error = err.error?.message ?? 'Não foi possível criar a conta.';
      }
    });
  }

  @HostListener('document:keydown.escape')
  close() {
    this.closed.emit();
  }
}
