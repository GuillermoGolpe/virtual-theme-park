import { Routes } from '@angular/router';
import { authenticationGuard } from './features/auth/guards/authentication.guard';

import { RegisterFormComponent } from './features/auth/components/register-form/register-form.component';
import { LoginFormComponent } from './features/auth/components/login-form/login-form.component';
import { HomeComponent } from './features/home/home.component';
import { AttractionsComponent } from './features/attraction/components/attractions/attractions.component';
import { EditProfileComponent } from './features/profile/components/edit-profile/edit-profile.component';
import { UsersListComponent } from './features/users/components/users-list/users-list.component';
import { CreateUserComponent } from './features/users/components/create-user/create-user.component';
import { UserRankingsComponent } from './features/ranking/components/user-rankings/user-rankings.component';
import { IncidentManagementComponent } from './features/incident/components/incident-management/incident-management.component';
import { AccessControlComponent } from './features/attraction-access/components/access-control/access-control.component';
import { SpecialEventsComponent } from './features/specialEvent/components/special-events/special-events.component';
import { AttractionExitComponent } from './features/attraction-exit/components/attraction-exit/attraction-exit.component';
import { SystemTimeComponent } from './features/time/components/system-time/system-time.component';
import { RewardsComponent } from './features/rewards/components/rewards/rewards.component';
import { GeneralReportComponent } from './features/reports/components/reports/reports.component';
import { StrategyManagementComponent } from './features/strategy/components/strategy/strategy.component';
import { MaintenancePageComponent } from './features/maintenance/components/maintenance/maintenance.component';
import { RecordsListComponent } from './features/point-records/components/records-list/records-list.component';
import { BuyTicketComponent } from './features/tickets/components/buy-ticket/buy-ticket.component';
import { TicketsComponent } from './features/tickets/components/tickets/tickets.component';

export const routes: Routes = [
    { 
        path: '',
        component: HomeComponent,
    },

    { 
        path: 'register',
        component: RegisterFormComponent,
    },

    { 
        path: 'login',
        component: LoginFormComponent,
    },

    {
        path: 'attractions',
        component: AttractionsComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'special-events',
        component: SpecialEventsComponent,
        canActivate: [authenticationGuard],
    },

    { 
        path: 'edit-profile',
        component: EditProfileComponent,
        canActivate: [authenticationGuard],
    },

    { 
        path: 'list-users',
        component: UsersListComponent,
        canActivate: [authenticationGuard],
    },

    { 
        path: 'create-user',
        component: CreateUserComponent,
        canActivate: [authenticationGuard],
    },

    { 
        path: 'rankings',
        component: UserRankingsComponent,
        canActivate: [authenticationGuard],
    },
    
    {
        path: 'incidents',
        component: IncidentManagementComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'access-control',
        component: AccessControlComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'attraction-exit',
        component: AttractionExitComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'rewards',
        component: RewardsComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'system-time',
        component: SystemTimeComponent,
    },

    {
        path: 'reports',
        component: GeneralReportComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'strategy',
        component: StrategyManagementComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'maintenance',
        component: MaintenancePageComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'records',
        component: RecordsListComponent,
        canActivate: [authenticationGuard],
    },

    {
        path: 'tickets',
        component: TicketsComponent,
        canActivate: [authenticationGuard],
    },
];
