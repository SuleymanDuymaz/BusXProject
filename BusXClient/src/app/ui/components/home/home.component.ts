import { Component, OnInit } from '@angular/core';
import { List_Station } from 'src/app/contracts/List_Station';
import { StationService } from 'src/app/services/common/models/station.service';

import { List_Journey } from 'src/app/contracts/List_Journey';
import { JourneyService } from 'src/app/services/common/models/journeyservice';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent implements OnInit {
  stations: List_Station[] = [];
  fromStationId: number | null = null;
  toStationId: number | null = null;
  journeyDate: string = '';

  journeys: List_Journey[] = [];

  constructor(
    private stationService: StationService,
    private journeyService: JourneyService,
    private router: Router
  ) {}

  async ngOnInit() {
    try {
      const data = await this.stationService.read();
      this.stations = data;
    } catch (err) {
      console.error('Station listesi alınamadı', err);
    }
  }
  getStationName(id: number): string {
  const station = this.stations.find(s => s.id === id);
  return station ? station.name : '';
}


 async search() {
  if (this.fromStationId === null || this.toStationId === null || !this.journeyDate) {
    alert('Lütfen kalkış, varış ve tarih seçin!');
    return;
  }

  try {
    const data: List_Journey[] = await this.journeyService.getWhere(
      this.fromStationId,
      this.toStationId,
      this.journeyDate
    );
    this.journeys = data;
    console.log('Yolculuk listesi başarıyla yüklendi.');


    this.router.navigate([
      '/journeys',
      this.fromStationId,
      this.toStationId,
      this.journeyDate
    ]);
  } catch (error) {
    console.error('Yolculuk listesi alınamadı:', error);
  }
}


}
