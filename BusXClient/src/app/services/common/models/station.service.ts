import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { List_Station } from 'src/app/contracts/List_Station';
import { HttpClientService } from '../http-client.service';

@Injectable({
  providedIn: 'root'
})
export class StationService {

  constructor(private httpClientService: HttpClientService) { }

  // Tüm istasyonları getir
  async read(
    successCallBack?: () => void,
    errorCallBack?: (errorMessage: string) => void
  ): Promise<List_Station[]> {

    const promiseData: Promise<List_Station[]> = this.httpClientService.get<List_Station[]>({
      controller: "stations" // backend'deki controller adı (api/stations)
    }).toPromise();

    promiseData
      .then(() => successCallBack && successCallBack())
      .catch((errorResponse: HttpErrorResponse) => {
        if (errorCallBack) errorCallBack(errorResponse.message);
      });

    return await promiseData;
  }
}
