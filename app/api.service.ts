import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  // POST: guarda texto
  saveText(text: string): Observable<any> {
    return this.http.post('/text', text, {
      responseType: 'json',
      headers: { 'Content-Type': 'text/plain' }
    });
  }

  // GET: obtiene texto
  getText(): Observable<string> {
    return this.http.get('/text', { responseType: 'text' });
  }
}
