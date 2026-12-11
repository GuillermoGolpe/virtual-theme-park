import { Directive, effect, inject, Input, signal, TemplateRef, ViewContainerRef } from '@angular/core';
import { AuthService } from '../../features/auth/services/auth.service';

@Directive({
  selector: '[appHasRole]',
  standalone: true,
})
export class HasRoleDirective {
  private hasView = false;
  private requiredRoles = signal<string[]>([]);

  private templateRef = inject(TemplateRef<unknown>);
  private viewContainer = inject(ViewContainerRef);
  private authService = inject(AuthService);

  @Input()
  set appHasRole(roles: string | string[]) {
    this.requiredRoles.set(Array.isArray(roles) ? roles : [roles]);
  }

  constructor() {
    effect(() => {
      const userRoles = this.authService.roles();
      const requiredRoles = this.requiredRoles();

      if (requiredRoles.length === 0) {
        this.updateView(false);
        return;
      }

      const hasRole = requiredRoles.some(role => userRoles.includes(role));
      this.updateView(hasRole);
    });
  }

  private updateView(show: boolean): void {
    if (show && !this.hasView) {
      this.viewContainer.createEmbeddedView(this.templateRef);
      this.hasView = true;
    } else if (!show && this.hasView) {
      this.viewContainer.clear();
      this.hasView = false;
    }
  }
}
