import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from './api.config';

@Injectable({
  providedIn: 'root'
})
export class UrlService {

  constructor(private http: HttpClient) { }

  public post(url: string): Observable<any> {
    return this.http.post(`${API_URL}/Url`, {
      url: url,
      domain: 'https://localhost:57650'
    });
  }

  public get(code: string): Observable<any> {
    return this.http.get(`${API_URL}/Url/${code}`);
  }

  public status(): Observable<{ count: number; limitReached: boolean }> {
    return this.http.get<{ count: number; limitReached: boolean }>(`${API_URL}/Url/status`);
  }
}
