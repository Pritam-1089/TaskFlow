import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ProjectService } from '../../services/project.service';
import { ProjectDto } from '../../models/api.models';

@Component({
  selector: 'app-projects',
  imports: [RouterLink, FormsModule],
  template: `
    <div class="page">
      <div class="header">
        <h1>Projects</h1>
        <button class="btn-primary" (click)="showForm = !showForm">+ New Project</button>
      </div>

      @if (showForm) {
        <div class="form-card">
          <form (ngSubmit)="onCreate()">
            <input [(ngModel)]="newName" name="name" placeholder="Project name" required />
            <input [(ngModel)]="newDesc" name="desc" placeholder="Description (optional)" />
            <div class="form-actions">
              <button type="submit" class="btn-primary" [disabled]="!newName">Create</button>
              <button type="button" class="btn-secondary" (click)="showForm = false">Cancel</button>
            </div>
          </form>
        </div>
      }

      <div class="projects-grid">
        @for (project of projects; track project.id) {
          <a [routerLink]="['/projects', project.id]" class="project-card">
            <h3>{{ project.name }}</h3>
            <p class="desc">{{ project.description || 'No description' }}</p>
            <div class="meta">
              <span>{{ project.memberCount }} members</span>
              <span>{{ project.taskCount }} tasks</span>
            </div>
            <div class="footer">Created by {{ project.createdBy }}</div>
          </a>
        } @empty {
          <div class="empty">
            <p>No projects yet. Create your first project to get started.</p>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; }
    h1 { font-size: 24px; color: #1a1a2e; margin: 0; }
    .btn-primary { background: #7c3aed; color: #fff; border: none; padding: 10px 20px; border-radius: 8px; font-size: 14px; font-weight: 600; cursor: pointer; }
    .btn-primary:hover { background: #6d28d9; }
    .btn-secondary { background: #f1f5f9; color: #374151; border: none; padding: 10px 20px; border-radius: 8px; font-size: 14px; cursor: pointer; }
    .form-card { background: #fff; padding: 20px; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.06); margin-bottom: 24px; }
    .form-card input { width: 100%; padding: 10px 14px; border: 1px solid #d1d5db; border-radius: 8px; font-size: 14px; margin-bottom: 12px; box-sizing: border-box; }
    .form-card input:focus { outline: none; border-color: #7c3aed; }
    .form-actions { display: flex; gap: 8px; }
    .projects-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 16px; }
    .project-card { background: #fff; padding: 24px; border-radius: 12px; text-decoration: none; color: inherit; box-shadow: 0 1px 4px rgba(0,0,0,0.06); border: 2px solid transparent; transition: border-color 0.2s; }
    .project-card:hover { border-color: #7c3aed; }
    .project-card h3 { margin: 0 0 8px; font-size: 18px; color: #1a1a2e; }
    .desc { color: #64748b; font-size: 14px; margin: 0 0 16px; }
    .meta { display: flex; gap: 16px; font-size: 13px; color: #94a3b8; margin-bottom: 12px; }
    .footer { font-size: 12px; color: #94a3b8; }
    .empty { text-align: center; padding: 48px; color: #94a3b8; }
  `]
})
export class ProjectsComponent implements OnInit {
  projects: ProjectDto[] = [];
  showForm = false;
  newName = '';
  newDesc = '';

  constructor(private projectService: ProjectService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.loadProjects();
  }

  loadProjects() {
    this.projectService.getAll().subscribe(p => { this.projects = p; this.cdr.markForCheck(); });
  }

  onCreate() {
    this.projectService.create(this.newName, this.newDesc || undefined).subscribe(() => {
      this.showForm = false;
      this.newName = '';
      this.newDesc = '';
      this.loadProjects();
    });
  }
}
