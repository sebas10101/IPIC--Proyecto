import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const roleGuard =
  (role: string): CanActivateFn =>
  () => {
    const auth = inject(AuthService);
    const router = inject(Router);

    if (auth.isAuthenticated() && auth.role()?.trim().toLocaleLowerCase() === role.trim().toLocaleLowerCase()) {
      return true;
    }
    return router.createUrlTree(['/login']);
  };
