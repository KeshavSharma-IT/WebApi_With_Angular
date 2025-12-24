import { Injectable } from '@angular/core';
import { City } from "../models/city";
import { HttpClient, HttpHandler, HttpHeaders } from "@angular/common/http";
import { Observable } from "rxjs";
const API_baseURL = "https://localhost:7095/api/";
@Injectable({
  providedIn: 'root'
})

export class CitiesService {

  cities: City[] = [];
  constructor(private httpClient:HttpClient) {    
  }

  public getCities(): Observable<City[]> {
    let headers = new HttpHeaders();
    //headers = headers.append("Authorization", `Bearer ${localStorage['Token']}`)
    headers = headers.append("Authorization", `Bearer ${localStorage['Token']}`);
    return this.httpClient.get<City[]>(`${API_baseURL}v1/Cities`, {headers:headers});
  }
  public postCity(city:City): Observable<City> {
    let headers = new HttpHeaders();
    headers = headers.append("Authorization", `Bearer ${localStorage['Token']}`)
    return this.httpClient.post<City>(`${API_baseURL}v1/Cities`,city, {headers:headers});
  }

  public putCity(city: City): Observable<string> {
    let headers = new HttpHeaders();
    headers = headers.append("Authorization", `Bearer ${localStorage['Token']}`)
    console.log(city.cityId);
    return this.httpClient.put<string>(`${API_baseURL}v1/Cities/${city.cityId}`, city, { headers: headers });
  }

  public deleteCity(cityId: string | null): Observable<string> {
    let headers = new HttpHeaders();
    headers = headers.append("Authorization", `Bearer ${localStorage['Token']}`)
    return this.httpClient.delete<string>(`${API_baseURL}v1/Cities/${cityId}`, { headers: headers });
  }
}
