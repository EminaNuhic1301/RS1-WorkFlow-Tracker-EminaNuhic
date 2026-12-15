import { NgModule } from '@angular/core';

import { AdminRoutingModule } from './admin-routing-module';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';
import { AdminSettingsComponent } from './admin-settings/admin-settings.component';

@NgModule({
  declarations: [AdminLayoutComponent, AdminSettingsComponent],
  imports: [AdminRoutingModule, SharedModule, AccountModule],
})
export class AdminModule {}
