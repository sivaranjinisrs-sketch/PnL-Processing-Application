import { Injectable } from '@angular/core';
import {
  HubConnection,
  HubConnectionBuilder,
  LogLevel
} from '@microsoft/signalr';

@Injectable({
  providedIn: 'root'
})
export class PnlSignalRService {

  private hubConnection?: HubConnection;

  startConnection(onRecordsUpdated: () => void): Promise<void> {

    this.hubConnection = new HubConnectionBuilder()
      .withUrl('https://localhost:7087/pnlHub')
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Information)
      .build();

    // Register event before starting connection
    this.hubConnection.on('PnLRecordsUpdated', onRecordsUpdated);

    return this.hubConnection.start();
  }
}