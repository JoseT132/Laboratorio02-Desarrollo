import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { ApiService } from './api.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterOutlet],
  templateUrl: './app.component.html'
})
export class AppComponent {
  title = 'site1';
  textToSave = '';
  textFromApi = '';

  constructor(private api: ApiService) {}

  guardar() {
    const payload = (this.textToSave ?? '').trim();
    this.api.saveText(payload).subscribe({
      next: (res) => console.log('POST ok:', res),
      error: (err) => console.error('POST error:', err)
    });
  }

  leer() {
    this.api.getText().subscribe({
      next: (txt) => this.textFromApi = typeof txt === 'string' ? txt : JSON.stringify(txt),
      error: (err) => console.error('GET error:', err)
    });
  }
}
