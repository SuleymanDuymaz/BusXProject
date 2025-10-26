import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { JourneysComponent } from './journey.component';


@NgModule({
  declarations: [JourneysComponent],
  imports: [
    CommonModule,
    RouterModule.forChild([
      { path: '', component: JourneysComponent } 
    ])
  ],
  exports: [JourneysComponent]
})
export class JourneysModule {}
