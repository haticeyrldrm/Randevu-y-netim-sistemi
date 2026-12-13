import { Routes } from '@angular/router';


export const routes: Routes = [
  {
    path:"login",
    component:LoginComponent
  },
  {
    path:"",
    component:LayoutsComponent,
    children:{
      path:"",
      component:HomeComponent
    }

  }
];

