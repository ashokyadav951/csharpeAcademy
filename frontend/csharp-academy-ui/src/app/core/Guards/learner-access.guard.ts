import { CanActivateFn } from '@angular/router';

/**
 * Auth-ready route guard placeholder for Phase 5 JWT authentication.
 * Currently allows access to the local learning workspace.
 */
export const learnerAccessGuard: CanActivateFn = () => true;
