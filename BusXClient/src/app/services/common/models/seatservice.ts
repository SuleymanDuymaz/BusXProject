import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { HttpClientService } from '../http-client.service';
import { List_Seat } from 'src/app/contracts/List_Seat';

@Injectable({
  providedIn: 'root'
})
export class SeatService {

  constructor(private httpClientService: HttpClientService) { }

  async read(
    journeyId: number,
    successCallBack?: () => void,
    errorCallBack?: (errorMessage: string) => void
  ): Promise<List_Seat[]> {


    const promiseData: Promise<List_Seat[]> = this.httpClientService.get<List_Seat[]>({
      controller: "Journeys",
      action: `${journeyId}/seats` 
    }).toPromise();

    promiseData
      .then(() => successCallBack && successCallBack())
      .catch((errorResponse: HttpErrorResponse) => {
        if (errorCallBack) errorCallBack(errorResponse.message);
      });

    return await promiseData;
  }
}
