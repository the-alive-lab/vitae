# Inference Lab — experimental visual definition (CP1–CP3)

Status: proposed experimental baseline, source-inspected; no runtime or visual verification yet.
Baseline: Vitae main a42c968de6bb8d19c9e67d390a9fb4c41a4f4c50.
Scope: existing Browser Lab, not the personal trajectory product.

## CP1: functional contract
Sources: App.razor, app.mjs, config.mjs, cases.json, runtimes/{wllama,webllm}.mjs, src/Vitae.BrowserLab and .github/workflows/blazor-pages.yml.
Preserve the eight synthetic cases verbatim, Spanish instruction, default Qwen3 0.6B, max 256 tokens, temperature zero, model configuration, individual first-case test, eight-case benchmark, ascending [1,2,4,8], descending [8,4,2,1], intermediate [3,5,6] sweeps. Browser sweeps force wllama and filter by hardware concurrency and isolation; native sweeps use an explicitly identified CPU backend and native capability limits. Preserve browser WebGPU option; native GPU equivalence is an open feasibility question, not a parity claim.
Capture capabilities, effective backend/model/configuration, load duration, per-case response, token count, wall time, TTFT, throughput, errors, cleanup errors, start/end and stop status. Preserve null when unavailable. Throughput baseline is (output_tokens-1)*1000/(end-first), only when defined. Distinguish first text chunk from first token when backend semantics differ.
Prevent overlapping runs. Stop is cooperative between cases/configurations, not forced interruption of inference or load. Per-case error ends current configuration; load error can continue next configuration; cleanup failure stops sweep. Keep accumulated evidence, including partial runs. Export JSON and ZIP containing results.json; snapshot current evidence. No new personal data, remote inference or persistence requirement. Browser PWA installation and isolation remain browser-specific; native installation is separate.

## CP2: routing evidence
Router at baseline skills/visual-design-router/SKILL.md and references/routing.md consulted. Selected Charles Design Principles (entrypoint blob 2bfd7aa700a171784c21291f19b02b5d2630be7c). Retrieved layout, style, color, type, layers, motion, states and process references. Apply content/state-first, shared edges, one primary action, semantic typography, explicit waiting and error states. UI UX Pro Max deferred until a concrete design-system search is needed; Frontend Design deferred until web-specific realization; Impeccable deferred until adaptation/review. No specialist scripts executed. Render and device checks pending.

## CP3: experience contract
Ordered regions (stable IDs):
1. identity: title Inference Lab, local inference purpose, synthetic corpus notice; platform identified separately.
2. environment: device/backend capability summary, expandable full diagnostics; unavailable values explicit.
3. configuration: mode, backend, thread count, model reference; show effective backend and sweep sequence; preserve input values and explain unsupported settings.
4. execution: primary Execute action, cooperative Stop action, current phase, configuration/case progress; no fabricated percentage or ETA.
5. evidence: accumulated run log, results and errors; retain full raw evidence, long text wraps, empty state explains what will appear.
6. export: JSON and ZIP actions adjacent to evidence, preserve ability to export partial evidence. Report export failure without losing results.
Region order and ownership invariant; narrow screens stack, wide screens may use adjacent columns only if reading/focus order and semantic grouping remain. Export moved after evidence deliberately. Native pickers, dialogs, scrolling, share/save mechanism and platform motion may differ. No WebView in Android realization.

### Components
CapabilitySummary: availability, value, reason, full diagnostics.
ConfigurationForm: labeled fields, selected and effective values, validation and explanation.
ExecutionControls: one primary action, stop as secondary; working state prevents duplicate submission; stop request acknowledged immediately.
RunProgress: phase, current configuration/case, known counts; indeterminate when unknown.
EvidenceLog: ordered entries, raw details, readable metrics, error context, no automatic scroll stealing when reading earlier entries.
ExportActions: formats JSON/ZIP, snapshot, export outcome; no claim of save before platform confirms.

### State model
Phase: idle, loading, inferring, cleaning up, finished. Outcome: none, completed, stopped, completed with errors, cleanup failure, no eligible configuration. StopRequested is a modifier, not a terminal phase. Errors belong to configuration/case and may coexist with later progress. Export state is independent. Configuration is snapshotted at start; edits must not mutate active run. Proposed UI locks active configuration for clarity; this differs from current editable controls and is reversible. Empty evidence distinct from failed or partial evidence. Stop during load does not imply load cancellation. Preserve raw error and user-readable explanation.
Test scenarios: empty, unsupported backend, no eligible threads, loading with unknown progress, long response, null metrics, stop during load/inference, case failure then next configuration, cleanup failure, repeat run, export during/after run, export failure.

### Visual language (experimental, not Vitae-wide brand)
Operational rather than marketing surface. Shared left edge, labels above fields, one primary action, restrained neutral surfaces and semantic status text; no decorative gradients or motion. Spacing scale 4/8/12/16/24/32 logical units; proposed type roles 24 title, 18 section, 16 body/control, 14 metadata, 12 technical detail minimum. System fonts allowed; tabular metrics when supported. One control shape family per platform; native controls may retain system styling. Semantic color roles surface/text/muted/border/accent/error/warning/success; exact palette and native mapping pending render/contrast checks. Minimum touch target 44 logical units (48dp preferred Android), desktop 40px; body contrast 4.5:1, large text/icons 3:1; keyboard/focus, accessible labels, text scaling, no horizontal overflow at 375 CSS px, reduced motion. Do not fake progress or hide meaningful wait: inference timing is the experiment.

## CP4 constraints from framework inspection
VSlices framework master bc3cb174d673231de16b716b9b224c4032f87afa README distinguishes Spaces (meaning), Work (Features with Eff<ALG, Response> Get(Request)), Grounding (capability implementations). Views.Abstract is currently Razor SDK net10.0, vTextInput<T> inherits Blazor InputBase<T>; not a platform-neutral renderer. Reuse semantic transformations where appropriate, not Razor components in MAUI. Existing BrowserLab targets net11.0. Package version/compatibility, actual Feature signatures, Android runtime binding and build tooling must be verified before CP4. Do not invent a generic rendering engine. Shared executable composition should express these region IDs and contracts minimally; measure changes across both realizations.

## Acceptance and remaining evidence
Compare against baseline behavior using same corpus and configuration where meaningful. Record backend differences explicitly. Test web and native builds, real inference, stop/error/cleanup/export, accessible layout and state playground at narrow/wide widths and on Android device. Compare raw export semantics, not exact generated text or performance. Then change region order, add a state/action, and change a native-only mechanism; record affected files and duplication. No runtime verification, compiled implementation or physical device validation performed in CP1–CP3. Native GPU parity remains open. This document is a proposed experimental definition, not a final product design.
