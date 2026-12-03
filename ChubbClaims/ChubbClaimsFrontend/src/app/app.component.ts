import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ClaimsApiService, Claim, Decisions, Outstanding, Role, Team, TrackClaim, Activity } from './claims-api.service';

interface Account { id: number; name: string; role: Role; initials: string; }
@Component({ selector: 'app-root', standalone: true, imports: [CommonModule, FormsModule, CurrencyPipe, DatePipe], templateUrl: './app.component.html' })
export class AppComponent implements OnInit {
  private readonly api = inject(ClaimsApiService);
  readonly accounts: Account[] = [
    { id: 1, name: 'Jane Doe', role: 'Claimant', initials: 'JD' },
    { id: 2, name: 'Alex Lee', role: 'Staff', initials: 'AL' },
    { id: 3, name: 'Sam Patel', role: 'Staff', initials: 'SP' },
    { id: 4, name: 'Morgan Chen', role: 'Manager', initials: 'MC' }
  ];
  active = this.accounts[0];
  page = 'overview';
  busy = false;
  error = '';
  success = '';
  claims: Claim[] = [];
  teamData: Team | null = null;
  outstandingData: Outstanding | null = null;
  selectedClaim: Claim | null = null;
  tracking: TrackClaim | null = null;
  decisionsData: Decisions | null = null;
  filterStatus = '';
  reportForm = { claimType: 0, description: '', amount: 0, incidentDate: '' };
  infoNote = '';
  assessment = { notes: '', outcome: 1 };
  settleNote = '';
  rejectReason = '';
  readonly statuses = ['Applied', 'Reviewing', 'Accepted', 'Settled', 'Rejected'];
  readonly types = ['Vehicle', 'Property'];
  ngOnInit(): void { this.load(); }
  get role(): Role { return this.active.role; }
  get pageTitle(): string { return this.page === 'overview' ? this.role === 'Claimant' ? 'Your claims' : this.role === 'Staff' ? 'Claims workspace' : 'Outstanding claims' : this.page === 'report' ? 'Report an incident' : this.page === 'team' ? 'Team performance' : 'Claims workspace'; }
  get openCount(): number { return this.claims.filter(c => c.status < 3).length; }
  get settledCount(): number { return this.claims.filter(c => c.status === 3).length; }
  get needsReviewCount(): number { return this.claims.filter(c => c.status < 2).length; }
  get acceptedCount(): number { return this.claims.filter(c => c.status === 2).length; }
  get selected(): Claim | null { return this.selectedClaim; }
  initials(name: string): string { return name.split(' ').map(part => part[0]).join(''); }
  setAccount(id: number): void { this.active = this.accounts.find(a => a.id === Number(id)) ?? this.accounts[0]; this.page = 'overview'; this.selectedClaim = null; this.tracking = null; this.decisionsData = null; this.load(); }
  navigate(page: string): void { this.page = page; this.clearMessages(); if (page === 'overview') this.load(); if (page === 'team') this.loadTeam(); }
  load(): void {
    this.clearMessages(); this.busy = true;
    if (this.role === 'Claimant') this.api.listMine(this.active.id).subscribe({ next: data => { this.claims = data; this.busy = false; }, error: e => this.fail(e) });
    else if (this.role === 'Staff') this.loadStaffClaims();
    else this.api.outstanding(this.active.id).subscribe({ next: data => { this.outstandingData = data; this.claims = data.claims; this.busy = false; }, error: e => this.fail(e) });
  }
  loadStaffClaims(): void { this.busy = true; const status = this.filterStatus === '' ? undefined : Number(this.filterStatus); this.api.staffClaims(this.active.id, status).subscribe({ next: data => { this.claims = data; this.busy = false; }, error: e => this.fail(e) }); }
  loadTeam(): void { this.busy = true; this.api.team(this.active.id).subscribe({ next: data => { this.teamData = data; this.busy = false; }, error: e => this.fail(e) }); }
  submitReport(): void { this.clearMessages(); this.busy = true; this.api.report(this.active.id, this.reportForm).subscribe({ next: claim => { this.busy = false; this.success = `Claim CL-${claim.id} has been submitted.`; this.reportForm = { claimType: 0, description: '', amount: 0, incidentDate: '' }; this.page = 'overview'; this.load(); this.success = `Claim CL-${claim.id} has been submitted.`; }, error: e => this.fail(e) }); }
  selectClaim(claim: Claim): void { this.selectedClaim = claim; this.tracking = null; this.decisionsData = null; this.clearMessages(); if (this.role === 'Claimant') this.api.track(this.active.id, claim.id).subscribe({ next: data => this.tracking = data, error: e => this.fail(e) }); }
  addInfo(): void { if (!this.selectedClaim) return; this.busy = true; this.api.addInfo(this.active.id, this.selectedClaim.id, this.infoNote).subscribe({ next: (activity: Activity) => { this.infoNote = ''; this.success = 'Additional information sent.'; this.busy = false; this.selectClaim(this.selectedClaim!); }, error: e => this.fail(e) }); }
  loadDecisions(): void { if (!this.selectedClaim) return; this.api.decisions(this.active.id, this.selectedClaim.id).subscribe({ next: data => this.decisionsData = data, error: e => this.fail(e) }); }
  assess(): void { if (!this.selectedClaim) return; this.runClaimAction(this.api.assess(this.active.id, this.selectedClaim.id, this.assessment.notes, Number(this.assessment.outcome)), 'Assessment saved.'); }
  settle(): void { if (!this.selectedClaim) return; this.runClaimAction(this.api.settle(this.active.id, this.selectedClaim.id, this.settleNote), 'Claim settled.'); }
  reject(): void { if (!this.selectedClaim) return; this.runClaimAction(this.api.reject(this.active.id, this.selectedClaim.id, this.rejectReason), 'Claim rejected.'); }
  private runClaimAction(request: import('rxjs').Observable<Claim>, message: string): void { this.busy = true; this.clearMessages(); request.subscribe({ next: claim => { this.success = message; this.busy = false; this.selectedClaim = claim; this.load(); this.success = message; }, error: e => this.fail(e) }); }
  statusName(status: number): string { return this.statuses[status] ?? 'Unknown'; }
  typeName(type: number): string { return this.types[type] ?? 'Other'; }
  statusClass(status: number): string { return this.statusName(status).toLowerCase(); }
  private clearMessages(): void { this.error = ''; this.success = ''; }
  private fail(error: Error): void { this.error = error.message; this.busy = false; }
}
