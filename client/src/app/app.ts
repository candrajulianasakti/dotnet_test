import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, Signal, signal } from '@angular/core';
import { lastValueFrom } from 'rxjs';
// import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  // imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private http = inject(HttpClient)
  protected title = 'Dating apps';
  // protected members: any; // any used for global param, tp jika data spesific jangan pakai Any
  protected members = signal<any>([]);

  // null return
  // ngOnInit(): void {
  //   throw new Error('Method not implemented.');
  // }

  // return from members
  // ngOnInit(): void {
  //   this.http.get('https://localhost:5001/api/members').subscribe({
  //     // next: response => this.members = response,  // used without signal
  //     next: response => this.members.set(response),
  //     error: error => console.log(error),
  //     complete: () => console.log("completed!!!")   // to auto close / unsubscribe data, jika tidak ada maka akan stay subscribe yang memakan memory
  //   })
  //   // throw new Error('Method not implemented.');
  // }
  // protected readonly title = signal('client');

  // async return from members
  async ngOnInit() {
    this.members.set(await this.getMembers())
  }
  async getMembers() {
    try {
      return lastValueFrom(this.http.get('https://localhost:5001/api/members'));
    } catch (error) {
      console.log(error);
      throw error;
    } 
  }
}