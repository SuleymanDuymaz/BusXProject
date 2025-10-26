import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { JourneyService } from 'src/app/services/common/models/journeyservice';
import { SeatService } from 'src/app/services/common/models/seatservice';
import { List_Seat } from 'src/app/contracts/List_Seat';

@Component({
  selector: 'app-journeys',
  templateUrl: './journeys.component.html',
  styleUrls: ['./journeys.component.scss']
})
export class JourneysComponent implements OnInit, OnDestroy {
  public journeys: any[] = [];
  public isLoading = true;
  public hasLoaded = false;
  public selectedJourneyId: number | null = null;
  public seats: List_Seat[] = [];
  public selectedSeats: { seat: string; gender: string }[] = []; 

  private fromStationId!: number;
  private toStationId!: number;
  private journeyDate!: string;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private journeyService: JourneyService,
    private seatService: SeatService
  ) {}

  ngOnInit() {
    this.route.params.subscribe(params => {
      this.fromStationId = Number(params['fromId']);
      this.toStationId = Number(params['toId']);
      this.journeyDate = params['date'];
      if (this.fromStationId && this.toStationId && this.journeyDate) {
        this.loadJourneys();
      }
    });

  window.addEventListener('message', this.handleSeatSelection);
  }

  ngOnDestroy() {
    window.removeEventListener('message', this.handleSeatSelection);
  }

handleSeatSelection = (event: MessageEvent) => {
  if (event.data?.type === 'SEATS_SELECTED') {
    const selectedSeats = event.data.seats;
    const journeyId = event.data.journeyId;

    // Hafızaya al
    this.selectedSeats = selectedSeats;
    this.selectedJourneyId = journeyId;

    if (selectedSeats.length > 0) {
      // ✅ JSON string olarak encode et
      const seatDataStr = encodeURIComponent(JSON.stringify(selectedSeats));
      this.router.navigate(['/ticket', journeyId, seatDataStr]);
    }
  }
};




  async loadJourneys() {
    this.isLoading = true;
    this.hasLoaded = false;
    try {
      const result = await this.journeyService.getWhere(
        this.fromStationId,
        this.toStationId,
        this.journeyDate
      );
      this.journeys = result || [];
    } catch (err) {
      console.error('Journeys yüklenirken hata oluştu:', err);
      this.journeys = [];
    } finally {
      this.isLoading = false;
      this.hasLoaded = true;
    }
  }

  async pickSeat(journeyId: number) {
    if (this.selectedJourneyId === journeyId) {
      this.selectedJourneyId = null;
      this.seats = [];
      return;
    }

    try {
      this.selectedJourneyId = journeyId;
      this.seats = await this.seatService.read(journeyId);
      console.log(`Seat listesi başarıyla yüklendi: ${this.seats.length} koltuk`);
    } catch (error) {
      console.error('SeatService.read çağrısında hata:', error);
      this.selectedJourneyId = null;
      this.seats = [];
    }
  }

  trackByJourneyId(index: number, journey: any): number {
    return journey.id;
  }
}