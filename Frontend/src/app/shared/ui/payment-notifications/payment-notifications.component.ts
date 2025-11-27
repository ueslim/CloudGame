import { Component, OnInit, OnDestroy } from "@angular/core";
import { Router } from "@angular/router";
import { PaymentNotificationsService, PaymentToast } from "../../services/payment-notifications.service";
import { Subscription } from "rxjs";

@Component({
  selector: "app-payment-notifications",
  templateUrl: "./payment-notifications.component.html",
  styleUrls: ["./payment-notifications.component.scss"],
})
export class PaymentNotificationsComponent implements OnInit, OnDestroy {
  toasts: PaymentToast[] = [];
  private sub?: Subscription;

  constructor(private notifications: PaymentNotificationsService, private router: Router) {}

  ngOnInit(): void {
    this.sub = this.notifications.toasts$.subscribe((ts) => (this.toasts = ts));
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  dismiss(id: number) {
    this.notifications.dismiss(id);
  }

  goToLibrary(): void {
    this.router.navigate(["/games/library"]);
  }

  goToStore(): void {
    this.router.navigate(["/games"]);
  }
}
