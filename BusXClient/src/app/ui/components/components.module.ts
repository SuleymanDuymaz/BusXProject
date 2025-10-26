import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HomeModule } from './home/home.module';
import { JourneysModule } from './journeys/journeys.module';
import { TicketModule } from './ticket/ticket.module';

@NgModule({
  declarations: [],
  imports: [CommonModule, HomeModule, JourneysModule, TicketModule],
  exports: [HomeModule, JourneysModule, TicketModule]  
})
export class ComponentsModule { }
