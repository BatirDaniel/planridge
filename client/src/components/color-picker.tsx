export function ColorPicker({
  colors,
  value,
  onChange,
}: {
  colors: readonly string[];
  value: string;
  onChange: (color: string) => void;
}) {
  return (
    <div className="flex flex-wrap gap-2.5" role="radiogroup">
      {colors.map((c) => (
        <button
          type="button"
          role="radio"
          aria-checked={value === c}
          aria-label={c}
          key={c}
          onClick={() => onChange(c)}
          className="ring-offset-background aria-checked:ring-foreground focus-visible:ring-ring size-7 rounded-full ring-offset-2 outline-none focus-visible:ring-2 aria-checked:ring-2"
          style={{ backgroundColor: c }}
        />
      ))}
    </div>
  );
}
