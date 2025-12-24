import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { RegisterUser } from '../models/register-user';
import { LoginUser } from '../models/login-user';
import { Observable } from 'rxjs';

const apiUrl: string = 'https://localhost:7095/api/v1/account/';
@Injectable({
  providedIn: 'root'
})
export class AccountService {
  currentUserName: string | null = null;

  constructor(private httpClient: HttpClient) { }

  public postRegister(registerUser: RegisterUser) :
    Observable <any> {
    return this.httpClient.post<any>(`${apiUrl}register`, registerUser);
    }
  public postLogin(loginUser: LoginUser) :
    Observable <any> {
    return this.httpClient.post<any>(`${apiUrl}login`, loginUser);
    }
  public getLogout() :Observable <string> {
    return this.httpClient.get<string>(`${apiUrl}logout`);
  }

  public postGenerateNewToken(): Observable<any> {
    var token = localStorage["Token"];
    var refreshToken = localStorage["RefreshToken"];
    //console.log(token);
    //console.log(refreshToken);

    return this.httpClient.post<any>(`${apiUrl}generate-new-jwt-token`, { token: token, refreshToken: refreshToken });
  }


  
}
