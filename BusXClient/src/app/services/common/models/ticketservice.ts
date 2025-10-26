import { Injectable } from '@angular/core';
import { HttpClientService } from '../http-client.service';
import { Create_Ticket } from 'src/app/contracts/Create_Ticket';
import { HttpErrorResponse } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class TicketService {

  constructor(private httpClientService: HttpClientService) { }

  // create metodu artık Promise döndürüyor
  create(ticket: Create_Ticket): Promise<void> {
    return new Promise((resolve, reject) => {
      this.httpClientService.post({
        controller: "Tickets",
        action: "checkout"
      }, ticket).toPromise();
     
    });
  }
}
