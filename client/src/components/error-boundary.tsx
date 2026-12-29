import { Component, type ErrorInfo, type ReactNode } from 'react';

import i18n from '@/i18n';
import { Button } from '@/components/ui/button';

/** Keeps a rendering error from leaving a blank page. */
export class ErrorBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  state = { failed: false };

  static getDerivedStateFromError() {
    return { failed: true };
  }

  componentDidCatch(error: Error, info: ErrorInfo) {
    console.error(error, info.componentStack);
  }

  render() {
    if (!this.state.failed) return this.props.children;
    return (
      <div className="flex min-h-svh flex-col items-center justify-center gap-4 p-6 text-center">
        <div>
          <h1 className="text-lg font-semibold">{i18n.t('errors.crashTitle')}</h1>
          <p className="text-muted-foreground mt-1 text-sm">{i18n.t('errors.crashBody')}</p>
        </div>
        <Button onClick={() => window.location.reload()}>{i18n.t('errors.reload')}</Button>
      </div>
    );
  }
}
