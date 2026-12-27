import { effect } from '@angular/core';
import { MessageService } from 'primeng/api';

type OperationSuccessToastOptions = {
  loading: () => boolean;
  operationSuccess: () => boolean | null;
  operationId: () => number;
  messageService: MessageService;
  toastKey: string;
  successDetail: string;
  getSuccessDetail?: () => string;
  resetOperationSuccess?: () => void;
  resetAfterSuccess?: boolean;
  onSuccess?: () => void;
  closeDelayMs?: number;
  life?: number;
};

export function registerOperationSuccessToastEffect(
  options: OperationSuccessToastOptions
) {
  let lastHandledId: number | null = null;
  effect(() => {
    const isLoading = options.loading();
    const success = options.operationSuccess();
    const operationId = options.operationId();

    if (lastHandledId === null) {
      lastHandledId = operationId;
      return;
    }

    if (operationId === lastHandledId) {
      return;
    }

    if (!isLoading && success) {
      const detail =
        options.getSuccessDetail?.() ?? options.successDetail;
      options.messageService.add({
        severity: 'success',
        summary: 'Success',
        detail,
        key: options.toastKey,
        life: options.life ?? 3000,
      });
      if (options.resetOperationSuccess && options.resetAfterSuccess !== false) {
        options.resetOperationSuccess();
      }

      if (options.onSuccess) {
        const delay = options.closeDelayMs ?? 0;
        if (delay > 0) {
          setTimeout(options.onSuccess, delay);
        } else {
          options.onSuccess();
        }
      }
    }

    lastHandledId = operationId;
  });
}
