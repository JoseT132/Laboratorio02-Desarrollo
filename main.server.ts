import { bootstrapApplication } from '@angular/platform-browser';
import { provideServerRendering } from '@angular/platform-server';
import { ApplicationConfig } from '@angular/core';

import { AppComponent } from './app/app.component';
import { appConfig } from './app/app.config';

const serverConfig: ApplicationConfig = {
  providers: [
    ...(appConfig.providers ?? []),
    provideServerRendering()
  ]
};

export default function bootstrap() {
  return bootstrapApplication(AppComponent, serverConfig);
}
