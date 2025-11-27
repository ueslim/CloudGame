import { Component, OnDestroy, OnInit } from "@angular/core";
import { ActivatedRoute } from "@angular/router";
import { Subject, interval, takeUntil, switchMap, catchError, of } from "rxjs";
import { PaymentsService, PaymentStatus } from "../../../shared/services/payments.service";
import { PaymentNotificationsService } from "src/app/shared/services/payment-notifications.service";

@Component({
  selector: "app-payment-status",
  templateUrl: "./payment-status.component.html",
})
export class PaymentStatusComponent implements OnInit, OnDestroy {
  private destroyed$ = new Subject<void>();
  private lastStatus: PaymentStatus | null = null;
  private paymentId!: string;

  constructor(
    private route: ActivatedRoute,
    private payments: PaymentsService,
    private notifications: PaymentNotificationsService
  ) {}

  ngOnInit(): void {
    this.paymentId = this.route.snapshot.paramMap.get("id")!;

    interval(1500)
      .pipe(
        takeUntil(this.destroyed$),
        switchMap(() =>
          this.payments.getStatus(this.paymentId).pipe(
            catchError(
              () => of({ status: "Pending" as PaymentStatus })
            )
          )
        )
      )
      .subscribe((res) => {
        const status = res.status;

        if (status !== this.lastStatus && status !== "Pending") {
          if (status === "Approved") {
            this.notifications.showPaymentApproved(
              "Seu jogo já foi adicionado à sua biblioteca (após o processamento dos eventos)."
            );
          } else if (status === "Declined") {
            this.notifications.showPaymentDeclined(
              "Não foi possível aprovar seu pagamento. Tente novamente ou use outro método."
            );
          }

          this.destroyed$.next();
          this.destroyed$.complete();
        }

        this.lastStatus = status;
      });
  }

  ngOnDestroy(): void {
    this.destroyed$.next();
    this.destroyed$.complete();
  }
}
