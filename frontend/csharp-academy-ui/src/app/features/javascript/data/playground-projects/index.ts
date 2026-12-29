import { PlaygroundProject } from '../../models/js-academy.models';
import { PROFILE_PORTFOLIO_PROJECT } from './profile-portfolio.project';
import { TASK_MANAGER_PROJECT } from './task-manager.project';
import { ECOMMERCE_SHOP_PROJECT } from './ecommerce-shop.project';
import { ANALYTICS_DASHBOARD_PROJECT } from './analytics-dashboard.project';

/**
 * Exactly 4 progressive JavaScript Playground projects × 3 levels = 12 experiences.
 */
export const PLAYGROUND_PROJECTS: PlaygroundProject[] = [
  PROFILE_PORTFOLIO_PROJECT,
  TASK_MANAGER_PROJECT,
  ECOMMERCE_SHOP_PROJECT,
  ANALYTICS_DASHBOARD_PROJECT,
];
