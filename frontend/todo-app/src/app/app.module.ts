import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

import { PriorityClassDirective } from './directives/priority-class.directive';
import { AutoFocusDirective } from './directives/auto-focus.directive';
import { TimeStatusPipe } from './pipes/time-status.pipe';
import { TagListPipe } from './pipes/tag-list.pipe';
import { routes } from './app.routes';

@NgModule({
  declarations: [],
  imports: [
    BrowserModule,
    ReactiveFormsModule,
    RouterModule.forRoot(routes),
    PriorityClassDirective,
    AutoFocusDirective,
    TimeStatusPipe,
    TagListPipe
  ],
  providers: [],
  bootstrap: []
})
export class AppModule { }