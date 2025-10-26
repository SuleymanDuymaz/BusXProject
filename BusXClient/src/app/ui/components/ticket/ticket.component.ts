import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TicketService } from 'src/app/services/common/models/ticketservice';
import { Create_Ticket } from 'src/app/contracts/Create_Ticket';

@Component({
  selector: 'app-ticket',
  templateUrl: './ticket.component.html',
  styleUrls: ['./ticket.component.scss']
})
export class TicketComponent implements OnInit {
  journeyId!: number;
  seatNos!: { seat: string; gender: string }[];
  cardName: string = '';
  passengerName: string = ''
  constructor(private route: ActivatedRoute, private ticketService: TicketService) {}

  ngOnInit() {
    this.route.params.subscribe(params => {
      this.journeyId = +params['journeyId'];
      const seatDataStr = params['seatNos'];
      this.seatNos = seatDataStr ? JSON.parse(decodeURIComponent(seatDataStr)) : [];
      console.log('Ticket sayfasına gelen veriler:', this.journeyId, this.seatNos);
    });
  }

  async pay() {
    try {
      if (!this.seatNos || !this.seatNos.length) {
        alert('Lütfen en az bir koltuk seçin.');
        return;
      }

      const checkoutRequest: Create_Ticket = {
        JourneyId: this.journeyId,
        SeatIds: this.seatNos.map(s => Number(s.seat)),
        Pnr: Math.random().toString(36).substring(2, 10).toUpperCase(),
        Gender: this.seatNos.map(s => s.gender).join(','),
        PassengerName: this.passengerName
      };

      console.log('Backend’e gönderilecek veri:', checkoutRequest);

      await this.ticketService.create(checkoutRequest);

      alert('Ödeme başarılı! Bilet(ler) oluşturuldu');
    } catch (error) {
      console.error('Bilet oluşturulurken hata:', error);
      alert('Bir hata oluştu, lütfen tekrar deneyin');
    }
  }
}
