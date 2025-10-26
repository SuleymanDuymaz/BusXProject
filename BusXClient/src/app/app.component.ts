import { Component, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { CustomToastrService, ToastrMessageType, ToastrPosition } from './services/ui/custom-toastr.service';


declare var $: any

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {


  constructor( private toastrService: CustomToastrService, private router: Router) {
   
  }

 

  loadComponent() {
    
  }
}
