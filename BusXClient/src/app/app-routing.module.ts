import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  {
    path: '',
    loadChildren: () =>
      import('./ui/components/home/home.module').then(m => m.HomeModule)
  },

  // Eğer direkt parametreli URL ile giriş istiyorsan:
  {
    path: 'journeys/:fromId/:toId/:date',
    loadChildren: () =>
      import('./ui/components/journeys/journeys.module').then(m => m.JourneysModule)
  },
  {
    path: 'ticket/:journeyId/:seatNos',
    loadChildren: () =>
      import('./ui/components/ticket/ticket.module').then(m => m.TicketModule)
  },
  // 404 için:
  { path: '**', redirectTo: '', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
