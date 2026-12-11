import React, { createContext, useCallback, useContext, useEffect, useId, useMemo, useRef, useState } from 'react';

const VinaPageExportContext = createContext({
  exportConfig: null,
  setExportConfig: () => {},
  registerOwner: () => {},
  updateOwnerHandlers: () => {},
  unregisterOwner: () => {}
});

export function VinaPageExportProvider({ children }) {
  const [meta, setMeta] = useState(null);
  const ownerRef = useRef(null);
  const handlersRef = useRef({
    onExportExcel: null,
    onExportPdf: null,
    onExportCsv: null,
    onPrimaryAction: null,
    extraActions: []
  });

  const registerOwner = useCallback((ownerId, config) => {
    ownerRef.current = ownerId;
    const excelFn = config?.onExportExcel || config?.onExcel || null;
    const pdfFn = config?.onExportPdf || config?.onPdf || null;
    const csvFn = config?.onExportCsv || config?.onCsv || null;
    const primaryFn = config?.primaryAction?.onClick || null;
    handlersRef.current = {
      onExportExcel: excelFn,
      onExportPdf: pdfFn,
      onExportCsv: csvFn,
      onPrimaryAction: primaryFn,
      extraActions: Array.isArray(config?.extraActions) ? config.extraActions : []
    };
    if (!config) {
      setMeta((prev) => (prev === null ? prev : null));
      return;
    }
    const nextScreenKey = config.screenKey || '';
    const nextTitle = config.title || config.label || '';
    const hasExcel = typeof excelFn === 'function';
    const hasPdf = typeof pdfFn === 'function';
    const hasCsv = typeof csvFn === 'function';
    const primaryLabel = config.primaryAction?.label || '';
    const hasPrimary = typeof primaryFn === 'function' && Boolean(primaryLabel);
    const extraCount = Array.isArray(config.extraActions) ? config.extraActions.length : 0;
    setMeta((prev) => {
      if (
        prev &&
        prev.ownerId === ownerId &&
        prev.screenKey === nextScreenKey &&
        prev.title === nextTitle &&
        prev.hasExcel === hasExcel &&
        prev.hasPdf === hasPdf &&
        prev.hasCsv === hasCsv &&
        prev.hasPrimary === hasPrimary &&
        prev.primaryLabel === primaryLabel &&
        prev.extraCount === extraCount
      ) {
        return prev;
      }
      return {
        ownerId,
        screenKey: nextScreenKey,
        title: nextTitle,
        hasExcel,
        hasPdf,
        hasCsv,
        hasPrimary,
        primaryLabel,
        extraCount
      };
    });
  }, []);

  const updateOwnerHandlers = useCallback((ownerId, config) => {
    if (ownerRef.current !== ownerId) return;
    handlersRef.current = {
      onExportExcel: config?.onExportExcel || config?.onExcel || null,
      onExportPdf: config?.onExportPdf || config?.onPdf || null,
      onExportCsv: config?.onExportCsv || config?.onCsv || null,
      onPrimaryAction: config?.primaryAction?.onClick || null,
      extraActions: Array.isArray(config?.extraActions) ? config.extraActions : []
    };
  }, []);

  const unregisterOwner = useCallback((ownerId) => {
    if (ownerRef.current !== ownerId) return;
    ownerRef.current = null;
    handlersRef.current = {
      onExportExcel: null,
      onExportPdf: null,
      onExportCsv: null,
      onPrimaryAction: null,
      extraActions: []
    };
    setMeta((prev) => (prev === null ? prev : null));
  }, []);

  const setExportConfig = useCallback((config) => {
    registerOwner('__direct__', config);
  }, [registerOwner]);

  const exportConfig = useMemo(() => {
    if (!meta) return null;
    return {
      screenKey: meta.screenKey,
      title: meta.title,
      label: meta.title,
      onExportExcel: meta.hasExcel ? (...args) => handlersRef.current.onExportExcel?.(...args) : null,
      onExcel: meta.hasExcel ? (...args) => handlersRef.current.onExportExcel?.(...args) : null,
      onExportPdf: meta.hasPdf ? (...args) => handlersRef.current.onExportPdf?.(...args) : null,
      onPdf: meta.hasPdf ? (...args) => handlersRef.current.onExportPdf?.(...args) : null,
      onExportCsv: meta.hasCsv ? (...args) => handlersRef.current.onExportCsv?.(...args) : null,
      primaryAction: meta.hasPrimary
        ? { label: meta.primaryLabel, onClick: (...args) => handlersRef.current.onPrimaryAction?.(...args) }
        : null,
      getExtraActions: () => handlersRef.current.extraActions || []
    };
  }, [meta]);

  const ctxValue = useMemo(
    () => ({ exportConfig, setExportConfig, registerOwner, updateOwnerHandlers, unregisterOwner }),
    [exportConfig, setExportConfig, registerOwner, updateOwnerHandlers, unregisterOwner]
  );

  return (
    <VinaPageExportContext.Provider value={ctxValue}>
      {children}
    </VinaPageExportContext.Provider>
  );
}

export function useVinaPageExportContext() {
  return useContext(VinaPageExportContext);
}

/**
 * Registers screen-specific Excel (.xlsx), PDF (.pdf), CSV & primary Row-2 CTA handlers with the active layout toolbar.
 * Stores handler closures in a ref so filter/data updates stay fresh without re-render loops.
 */
export function useVinaPageExport(config) {
  const ownerId = useId();
  const { registerOwner, updateOwnerHandlers, unregisterOwner } = useContext(VinaPageExportContext);
  const latestRef = useRef(config);
  latestRef.current = config;

  useEffect(() => {
    updateOwnerHandlers(ownerId, latestRef.current);
  });

  const screenKey = config?.screenKey || '';
  const title = config?.title || config?.label || '';
  const hasExcel = typeof (config?.onExportExcel || config?.onExcel) === 'function';
  const hasPdf = typeof (config?.onExportPdf || config?.onPdf) === 'function';
  const hasCsv = typeof (config?.onExportCsv || config?.onCsv) === 'function';
  const primaryLabel = config?.primaryAction?.label || '';
  const hasPrimary = typeof config?.primaryAction?.onClick === 'function' && Boolean(primaryLabel);
  const extraCount = Array.isArray(config?.extraActions) ? config.extraActions.length : 0;
  const isActive = Boolean(config);

  useEffect(() => {
    registerOwner(ownerId, isActive ? latestRef.current : null);
  }, [ownerId, registerOwner, isActive, screenKey, title, hasExcel, hasPdf, hasCsv, hasPrimary, primaryLabel, extraCount]);

  useEffect(() => {
    return () => unregisterOwner(ownerId);
  }, [ownerId, unregisterOwner]);
}
