import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TicketComponent } from './ticket.component';
import { FormsModule } from '@angular/forms';
@NgModule({
  declarations: [TicketComponent],
  imports: [
    CommonModule,
     FormsModule,
    RouterModule.forChild([
      { path: '', component: TicketComponent } 
    ])
  ]
})
export class TicketModule {}
