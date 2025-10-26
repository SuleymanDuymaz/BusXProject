import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { HttpClientService } from '../http-client.service';
import { List_Journey } from 'src/app/contracts/List_Journey';
import { firstValueFrom } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class JourneyService {

  constructor(private httpClientService: HttpClientService) {}

  /**
   * Tüm yolculukları getirir.
   */
  async read(
    successCallBack?: () => void,
    errorCallBack?: (errorMessage: string) => void
  ): Promise<List_Journey[]> {
    try {
      const data = await this.httpClientService.get<List_Journey[]>({
        controller: "journeys"
      }).toPromise();

      if (successCallBack) successCallBack();
      return data || [];
    } 
    catch (error) {
      const err = error as HttpErrorResponse;
      if (errorCallBack) errorCallBack(err.message);
      console.error("Yolculuk listesi alınırken hata oluştu:", err);
      return [];
    }
  }

  /**
   * Belirli kriterlere göre (from, to, date) yolculukları getirir.
   * API endpoint: GET /api/journeys/GetWhere?from=1&to=2&date=2025-10-22
   */
  async getWhere(from: number, to: number, date: string): Promise<List_Journey[]> {
    try {
      const queryString = `from=${from}&to=${to}&date=${date}`;
      const observable = this.httpClientService.get<List_Journey[]>({
        controller: "Journeys",
        
        queryString: queryString
      });

      const data = await firstValueFrom(observable);
      return data || [];
    } 
    catch (error) {
      const err = error as HttpErrorResponse;
      console.error("getWhere isteği sırasında hata oluştu:", err);
      return [];
    }
  }
}
