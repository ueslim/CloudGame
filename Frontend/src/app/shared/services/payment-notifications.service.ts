import { Injectable } from "@angular/core";
import { Subject } from "rxjs";

export type PaymentToastType = "success" | "error";
export type PaymentStatus = "Approved" | "Declined";

export interface PaymentToast {
  id: number;
  type: PaymentToastType;
  title: string;
  message: string;
  status?: PaymentStatus;
}

@Injectable({ providedIn: "root" })
export class PaymentNotificationsService {
  private counter = 0;
  private toastsSubject = new Subject<PaymentToast[]>();
  private current: PaymentToast[] = [];

  toasts$ = this.toastsSubject.asObservable();

  showSuccess(title: string, message: string) {
    this.addToast("success", title, message);
  }

  showError(title: string, message: string) {
    this.addToast("error", title, message);
  }

  showPaymentApproved(message: string) {
    this.addToast("success", "Pagamento aprovado!", message, "Approved");
  }

  showPaymentDeclined(message: string) {
    this.addToast("error", "Pagamento recusado", message, "Declined");
  }

  dismiss(id: number) {
    this.current = this.current.filter((t) => t.id !== id);
    this.toastsSubject.next(this.current);
  }

  private addToast(type: PaymentToastType, title: string, message: string, status?: PaymentStatus) {
    const toast: PaymentToast = {
      id: ++this.counter,
      type,
      title,
      message,
      status,
    };

    this.current = [...this.current, toast];
    this.toastsSubject.next(this.current);

    setTimeout(() => this.dismiss(toast.id), 5000);
  }
}
