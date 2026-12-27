export type SidebarMappingStatus =
  | 'Connected'
  | 'Content Missing'
  | 'Route Missing'
  | 'Mapping Incorrect'
  | 'Coming Soon';

export interface SidebarTopicItem {
  /** Stable unique ID for expand/collapse state tracking */
  id: string;
  /** Display label matching W3Schools C# Tutorial hierarchy */
  label: string;
  /** Optional Bootstrap Icon class (kept subtle) */
  icon?: string;
  /** Real Angular route path (ONLY set when status is 'Connected') */
  route?: string | string[];
  /** Actual SQL Server CourseModules.Id when mapped */
  moduleId?: number;
  /** Actual SQL Server Lessons.Id when mapped to a specific DB lesson */
  lessonId?: number;
  /** Existing SQL Server Lessons.Slug for completion checkmark & active matching */
  lessonSlug?: string;
  /** Matching CourseModules.ModuleCode for roadmap mapping traceability */
  moduleCode?: string;
  /** Audit status documenting real DB/content availability */
  mappingStatus?: SidebarMappingStatus;
  /** Optional small label badge (e.g. '15') */
  badge?: string;
  /** Nested subtopics rendered as an accordion inside the group */
  children?: SidebarTopicItem[];
}

export interface SidebarSection {
  id: string;
  title: string;
  icon: string;
  /** Default expanded state on first load */
  defaultExpanded?: boolean;
  items: SidebarTopicItem[];
}
