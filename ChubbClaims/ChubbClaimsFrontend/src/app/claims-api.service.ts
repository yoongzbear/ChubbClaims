import { Injectable, inject } from '@angular/core';
import {
  HttpClient,
  HttpErrorResponse,
  HttpHeaders,
  HttpParams,
} from '@angular/common/http';
import { Observable, catchError, throwError } from 'rxjs';

export type Role = 'Claimant' | 'Staff' | 'Manager';
export interface Claim {
  id: number;
  userId: number;
  claimantName: string;
  claimType: number;
  description: string;
  amount: number;
  status: number;
  incidentDate: string;
  submittedAt: string;
  updatedAt: string;
  assignedStaffId: number | null;
  assignedStaffName: string | null;
}
export interface Activity {
  id: number;
  kind: number;
  note: string;
  resultingStatus: number | null;
  authorUserId: number;
  authorName: string;
  createdAt: string;
}
export interface TrackClaim {
  claim: Claim;
  activities: Activity[];
}
export interface Decisions {
  claimId: number;
  currentStatus: number;
  decisions: {
    activityId: number;
    status: number;
    note: string;
    authorName: string;
    createdAt: string;
  }[];
}
export interface Team {
  unassignedOpenClaims: number;
  openClaims: number;
  settledClaims: number;
  rejectedClaims: number;
  settledAmount: number;
  staff: {
    userId: number;
    name: string;
    username: string;
    reviewing: number;
    accepted: number;
    settled: number;
    rejected: number;
    openClaims: number;
    settledAmount: number;
  }[];
}
export interface Outstanding {
  count: number;
  totalAmount: number;
  claims: Claim[];
}

@Injectable({ providedIn: 'root' })
export class ClaimsApiService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api';
  private headers(userId: number): HttpHeaders {
    return new HttpHeaders({ 'X-User-Id': String(userId) });
  }
  private request<T>(call: Observable<T>): Observable<T> {
    return call.pipe(
      catchError((error: HttpErrorResponse) =>
        throwError(
          () =>
            new Error(
              error.error?.message ??
                error.message ??
                'Unable to reach the claims service.',
            ),
        ),
      ),
    );
  }
  listMine(userId: number): Observable<Claim[]> {
    return this.request(
      this.http.get<Claim[]>(`${this.base}/claimant/claims`, {
        headers: this.headers(userId),
      }),
    );
  }
  report(userId: number, body: object): Observable<Claim> {
    return this.request(
      this.http.post<Claim>(`${this.base}/claimant/claims`, body, {
        headers: this.headers(userId),
      }),
    );
  }
  track(userId: number, id: number): Observable<TrackClaim> {
    return this.request(
      this.http.get<TrackClaim>(`${this.base}/claimant/claims/${id}`, {
        headers: this.headers(userId),
      }),
    );
  }
  addInfo(userId: number, id: number, note: string): Observable<Activity> {
    return this.request(
      this.http.post<Activity>(
        `${this.base}/claimant/claims/${id}/info`,
        { note },
        { headers: this.headers(userId) },
      ),
    );
  }
  decisions(userId: number, id: number): Observable<Decisions> {
    return this.request(
      this.http.get<Decisions>(`${this.base}/claimant/claims/${id}/decisions`, {
        headers: this.headers(userId),
      }),
    );
  }
  staffClaims(userId: number, status?: number): Observable<Claim[]> {
    let params = new HttpParams();
    if (status !== undefined) params = params.set('status', status);
    return this.request(
      this.http.get<Claim[]>(`${this.base}/staff/claims`, {
        headers: this.headers(userId),
        params,
      }),
    );
  }
  assess(
    userId: number,
    id: number,
    notes: string,
    outcome: number,
  ): Observable<Claim> {
    return this.request(
      this.http.post<Claim>(
        `${this.base}/staff/claims/${id}/assess`,
        { notes, outcome },
        { headers: this.headers(userId) },
      ),
    );
  }
  settle(userId: number, id: number, notes: string): Observable<Claim> {
    return this.request(
      this.http.post<Claim>(
        `${this.base}/staff/claims/${id}/settle`,
        { notes },
        { headers: this.headers(userId) },
      ),
    );
  }
  reject(userId: number, id: number, reason: string): Observable<Claim> {
    return this.request(
      this.http.post<Claim>(
        `${this.base}/staff/claims/${id}/reject`,
        { reason },
        { headers: this.headers(userId) },
      ),
    );
  }
  team(userId: number): Observable<Team> {
    return this.request(
      this.http.get<Team>(`${this.base}/staff/team`, {
        headers: this.headers(userId),
      }),
    );
  }
  outstanding(userId: number): Observable<Outstanding> {
    return this.request(
      this.http.get<Outstanding>(`${this.base}/manager/claims/outstanding`, {
        headers: this.headers(userId),
      }),
    );
  }
}
