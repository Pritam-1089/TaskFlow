import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ProjectDto, ProjectDetailDto, MemberDto } from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class ProjectService {
  private apiUrl = 'https://localhost:7001/api/projects';

  constructor(private http: HttpClient) {}

  getAll(): Observable<ProjectDto[]> {
    return this.http.get<ProjectDto[]>(this.apiUrl);
  }

  getDetail(id: number): Observable<ProjectDetailDto> {
    return this.http.get<ProjectDetailDto>(`${this.apiUrl}/${id}`);
  }

  create(name: string, description?: string): Observable<ProjectDto> {
    return this.http.post<ProjectDto>(this.apiUrl, { name, description });
  }

  addMember(projectId: number, userId: number, role: string): Observable<MemberDto> {
    return this.http.post<MemberDto>(`${this.apiUrl}/${projectId}/members`, { userId, role });
  }

  removeMember(projectId: number, memberId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${projectId}/members/${memberId}`);
  }
}
