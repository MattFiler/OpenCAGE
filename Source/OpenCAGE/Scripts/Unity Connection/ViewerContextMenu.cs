using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using OpenCAGE.DockPanels;
using OpenCAGE.Theming;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace OpenCAGE.UnityConnection
{
    /// <summary>
    /// The viewport's right-click menu (issue 704), drawn here rather than in the viewer: a ContextMenuStrip
    /// themed like the editor's other menus, put up where the viewer says a right click landed
    /// (VIEWPORT_CONTEXT_MENU). Its entries are what the viewport's shortcuts do to the selection, greyed out
    /// as the viewer says they have nothing to act on. Copy, Paste, Duplicate and Delete are this side's:
    /// they go through the very handlers the viewport's Ctrl+C, Ctrl+V, Ctrl+D and Delete land in, so a
    /// paste from the menu is placed exactly as one from the key. The rest are the viewer's, asked for with
    /// VIEWPORT_ACTION and run there through the same methods their shortcuts run.
    /// </summary>
    public static class ViewerContextMenu
    {
        private static ContextMenuStrip _menu;
        private static ToolStripMenuItem _copy;
        private static ToolStripMenuItem _paste;
        private static ToolStripMenuItem _duplicate;
        private static ToolStripMenuItem _delete;
        private static ToolStripMenuItem _focus;
        private static ToolStripMenuItem _snapToFloor;
        private static ToolStripMenuItem _hide;
        private static ToolStripMenuItem _unhideAll;
        private static ToolStripMenuItem _stepInto;
        private static ToolStripMenuItem _openComposite;
        private static ToolStripMenuItem _selectParent;
        private static ToolStripMenuItem _deselectAll;
        private static ToolStripSeparator _refactorSeparator;
        private static ToolStripMenuItem _deinstance;
        private static ToolStripMenuItem _createVariant;
        private static ToolStripMenuItem _createComposite;
        private static ToolStripMenuItem _createBrush;
        private static ToolStripMenuItem _editBrush;
        private static ToolStripMenuItem _matchCollision;

        //Where the right click was, as fractions of the viewport: a brush made from the menu goes where it lands
        private static float _clickX, _clickY;

        //The viewer has been told the menu is up, and not yet that it has gone
        private static bool _open;

        public static bool IsOpen => _open && _menu != null && !_menu.IsDisposed && _menu.Visible;

        static ViewerContextMenu()
        {
            //Nothing the menu names survives a load; raised off the loader's thread
            Singleton.OnLevelLoaded += content => CloseFromAnyThread();
        }

        public static bool TryApply(Packet packet)
        {
            if (packet == null)
                return false;

            CommandsEditor editor = Singleton.Editor;
            if (editor == null || editor.IsDisposed)
                return false;

            if (editor.InvokeRequired)
            {
                try
                {
                    editor.BeginInvoke(new Action(() => ApplyCore(packet)));
                    return true;
                }
                catch (Exception ex)
                {
                    Debug.Log("Websocket", "Failed to queue viewer context menu on UI thread: " + ex.Message);
                    return false;
                }
            }

            return ApplyCore(packet);
        }

        private static bool ApplyCore(Packet packet)
        {
            switch (packet.packet_event)
            {
                case PacketEvent.VIEWPORT_CONTEXT_MENU:
                    return Show(packet);
                case PacketEvent.VIEWPORT_CONTEXT_MENU_DISMISS:
                    Close();
                    return true;
                default:
                    return false;
            }
        }

        /* Put the menu up for a right click in the viewport. Nothing without a populated composite to act
           on: the viewer only asks with one loaded, but a level may have gone since it asked. */
        private static bool Show(Packet packet)
        {
            CompositeBrowser commands = Singleton.Editor?.CompositeBrowser;
            //Level is there from the moment a load begins; its commands only once it is done
            if (commands?.Content == null || !commands.Content.IsLevelDataLoaded)
                return false;

            CompositeDisplay display = commands.CompositeDisplay;
            if (display == null || display.IsDisposed || !display.Populated)
                return false;

            Close();
            LevelViewerPanel panel = Singleton.Editor?.LevelViewerPanel;
            if (panel == null || panel.IsDisposed)
                return false;
            EnsureMenu(panel);

            //Greyed as the viewer's own menu greyed them; Paste needs the clipboard too, which only this side knows
            _copy.Enabled = packet.context_menu_has_selection;
            _paste.Enabled = packet.context_menu_can_paste && EntityClipboard.HasContent;
            _duplicate.Enabled = packet.context_menu_has_selection;
            _delete.Enabled = packet.context_menu_has_selection;
            _focus.Enabled = packet.context_menu_can_focus;
            //Z with nothing selected in the viewport frames all its geometry, and so does this
            _focus.Text = packet.context_menu_focus_frames_all ? "Frame All" : "Focus on Selection";
            _snapToFloor.Enabled = packet.context_menu_can_snap_to_floor;
            _hide.Enabled = packet.context_menu_can_hide;
            _unhideAll.Enabled = packet.context_menu_can_unhide_all;
            _stepInto.Enabled = packet.context_menu_can_step_into;
            _selectParent.Enabled = packet.context_menu_can_select_parent;
            _deselectAll.Enabled = packet.context_menu_has_selection;

            /* The refactors act on the selection as the entity list holds it: the list follows a viewport pick
               at once, where the inspector (and so the packet's own selection) catches up a moment later. */
            List<Entity> selected = display.EntityListPanel?.List?.SelectedEntities ?? new List<Entity>();
            panel.FindReferencesSeparator.Visible = panel.FindReferencesItem.Visible = selected.Count == 1;
            _openComposite.Visible = InstancedComposite(selected) != null;
            bool deinstance = CompositeRefactoring.CanDeinstance(selected, commands.Content.Level.Commands);
            bool variant = CompositeRefactoring.CanCreateVariant(selected, commands.Content.Level.Commands);
            bool create = selected.Count != 0;
            _deinstance.Visible = deinstance;
            _createVariant.Visible = variant;
            _createComposite.Visible = create;
            _createComposite.Enabled = CompositeRefactoring.CanCreateComposite(selected);
            //From what was decided: an item's Visible reads false while its menu is not on screen, which it isn't yet
            _refactorSeparator.Visible = deinstance || variant || create;

            //Brushes: made where the right click landed; a lone selected brush can be edited
            _clickX = packet.context_menu_viewport_x;
            _clickY = packet.context_menu_viewport_y;
            _createBrush.Enabled = Send.Connected;
            _editBrush.Visible = selected.Count == 1 && Brushwork.BrushService.IsBrush(commands.Content.Level, display.Composite, selected[0]);
            _matchCollision.Visible = selected.Count != 0 && !_editBrush.Visible && selected.All(o => Brushwork.CollisionMatch.CanMatch(commands.Content.Level, display.Composite, o));

            /* Where the click landed, through the panel the viewer is embedded in - the viewer reports it as
               a fraction of its window, and that panel's client area IS that window. The cursor otherwise,
               which is where the click was a moment ago. */
            Point at;
            if (!panel.TryGetViewportScreenPoint(packet.context_menu_viewport_x, packet.context_menu_viewport_y, out at))
            {
                at = Cursor.Position;
            }

            /* Themed on the way up, every time. The other context menus hang off a control and are walked by
               the theme with their form; this one hangs off nothing, so a theme switched since it was last up
               would never reach it. In light mode this only puts back what dark mode set. */
            ThemeEngine.Apply(_menu, ThemeManager.IsDark);

            _menu.Show(at);
            if (!_menu.Visible)
                return false;

            _open = true;
            Send.SendViewportAction(ViewportAction.ContextMenuOpened);
            return true;
        }

        /// <summary>Take the menu down, if it is up. The viewer hears through the menu's own Closed.</summary>
        public static void Close()
        {
            if (_menu == null || _menu.IsDisposed)
                return;

            if (_menu.Visible)
                _menu.Close();
            else if (_open)
                Menu_Closed(_menu, null);
        }

        private static void CloseFromAnyThread()
        {
            CommandsEditor editor = Singleton.Editor;
            if (editor == null || editor.IsDisposed)
                return;

            if (editor.InvokeRequired)
            {
                try { editor.BeginInvoke(new Action(Close)); }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
                return;
            }

            Close();
        }

        private static void Menu_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            if (!_open)
                return;

            _open = false;
            Send.SendViewportAction(ViewportAction.ContextMenuClosed);
        }

        /* The same entries, order and shortcut text as the viewer's own menu had. Built once; the enabled
           states are set each time it opens. */
        private static void EnsureMenu(LevelViewerPanel panel)
        {
            if (_menu == panel.ViewportContextMenu)
                return;

            _menu = panel.ViewportContextMenu;
            _menu.Closed += Menu_Closed;

            _copy = Item("Copy", "Ctrl+C", (sender, e) => RequestAsViewport(PacketEvent.ENTITY_CLIPBOARD_COPY));
            _paste = Item("Paste", "Ctrl+V", (sender, e) => RequestAsViewport(PacketEvent.ENTITY_CLIPBOARD_PASTE));
            _duplicate = Item("Duplicate", "Ctrl+D", (sender, e) => RequestAsViewport(PacketEvent.ENTITY_DUPLICATE_REQUEST));
            _delete = Item("Delete", "Delete", (sender, e) => RequestAsViewport(PacketEvent.ENTITY_DELETE_REQUEST));
            _focus = Item("Focus on Selection", "Z", (sender, e) => Send.SendViewportAction(ViewportAction.FocusOnSelection));
            _snapToFloor = Item("Snap to Floor", "Shift+End", (sender, e) => Send.SendViewportAction(ViewportAction.SnapToFloor));
            _hide = Item("Hide", "H", (sender, e) => Send.SendViewportAction(ViewportAction.Hide));
            _unhideAll = Item("Unhide All", "Shift+H", (sender, e) => Send.SendViewportAction(ViewportAction.UnhideAll));
            //Ctrl+middle click and '-', which the viewer's menu showed no text for either
            _stepInto = Item("Step Into Composite", null, (sender, e) => Send.SendViewportAction(ViewportAction.StepIntoComposite));
            //The instanced composite on its own, as a double click on it in the Composite Browser opens it
            _openComposite = Item("Open Composite", null, (sender, e) =>
            {
                Composite composite = InstancedComposite(SelectedInList());
                if (composite != null)
                    Singleton.Editor?.CompositeBrowser?.LoadComposite(composite);
            });
            EditorIcons.Bind(_openComposite, EditorIcon.Composite);
            _selectParent = Item("Select Parent Composite", null, (sender, e) => Send.SendViewportAction(ViewportAction.SelectParentComposite));
            _deselectAll = Item("Deselect All", "Escape", (sender, e) => Send.SendViewportAction(ViewportAction.DeselectAll));
            _refactorSeparator = new ToolStripSeparator();
            _deinstance = Item("De-instance Composite Instance", null, (sender, e) =>
            {
                List<Entity> selected = SelectedInList();
                if (selected.Count == 1 && selected[0] is FunctionEntity instance)
                    CompositeRefactoring.Deinstance(instance);
            });
            _createVariant = Item("Create Composite Variant...", null, (sender, e) =>
            {
                List<Entity> selected = SelectedInList();
                if (selected.Count == 1 && selected[0] is FunctionEntity instance)
                    CompositeRefactoring.CreateVariant(instance);
            });
            _createComposite = Item("Create Composite From Selected...", null, (sender, e) => CompositeRefactoring.CreateComposite(SelectedInList()));
            _createBrush = new ToolStripMenuItem("Create Brush");
            _createBrush.DropDownItems.Add(Item("Box", null, (sender, e) => Brushwork.BrushPlacement.RequestAt(Brushwork.BrushKind.Box, _clickX, _clickY)));
            _createBrush.DropDownItems.Add(Item("Plane", null, (sender, e) => Brushwork.BrushPlacement.RequestAt(Brushwork.BrushKind.Plane, _clickX, _clickY)));
            _editBrush = Item("Edit Brush...", null, (sender, e) =>
            {
                List<Entity> selected = SelectedInList();
                CompositeDisplay display = Singleton.Editor?.CompositeDisplay;
                if (selected.Count == 1 && display?.Composite != null)
                    new BrushEditor(display.Composite, selected[0]).Show();
            });
            _matchCollision = Item("Create Collision to Match", null, (sender, e) => MatchCollision(SelectedInList()));
            EditorIcons.Bind(_deinstance, EditorIcon.DeinstanceComposite);
            EditorIcons.Bind(_createVariant, EditorIcon.CompositeVariant);
            EditorIcons.Bind(_createComposite, EditorIcon.CreateCompositeFromSelected);

            //Place the designer items between the brush and refactoring commands.
            _menu.Items.Remove(panel.FindReferencesItem);
            _menu.Items.Remove(panel.FindReferencesSeparator);
            _menu.Items.AddRange(new ToolStripItem[]
            {
                _copy,
                _paste,
                _duplicate,
                _delete,
                new ToolStripSeparator(),
                _focus,
                _snapToFloor,
                _hide,
                _unhideAll,
                new ToolStripSeparator(),
                _stepInto,
                _openComposite,
                _selectParent,
                _deselectAll,
                new ToolStripSeparator(),
                _createBrush,
                _editBrush,
                _matchCollision,
                _refactorSeparator,
                panel.FindReferencesItem,
                panel.FindReferencesSeparator,
                _deinstance,
                _createVariant,
                _createComposite,
            });
        }

        /* Collision made from what each selected ModelReference draws (solid: walked on, shot at), replacing what it had - one undo
           step each, as the tools make it (Brushwork.CollisionMatch) */
        private static void MatchCollision(List<Entity> selected)
        {
            CompositeDisplay display = Singleton.Editor?.CompositeDisplay;
            CathodeLib.Level level = display?.Content?.Level;
            if (level == null || display.Composite == null)
                return;
            List<string> failed = new List<string>();
            foreach (Entity entity in selected)
            {
                if (!(entity is FunctionEntity function) || !Brushwork.CollisionMatch.CanMatch(level, display.Composite, function))
                    continue;
                string name = level.Commands.Utils.GetEntityName(display.Composite, entity);
                try { Brushwork.CollisionMatch.Apply(level, display.Composite, function, new Brushwork.CollisionMatch.Options(), "Create collision to match " + name); }
                catch (Brushwork.BrushException e) { failed.Add(name + ": " + e.Message); }
            }
            if (failed.Count != 0)
                MessageBox.Show(string.Join("\n", failed.Take(10)), "Create Collision to Match", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static List<Entity> SelectedInList()
        {
            return Singleton.Editor?.CompositeDisplay?.EntityListPanel?.List?.SelectedEntities ?? new List<Entity>();
        }

        /* The composite a lone selected composite instance instances, or null for anything else */
        private static Composite InstancedComposite(List<Entity> selected)
        {
            if (selected == null || selected.Count != 1 || !(selected[0] is FunctionEntity instance) || instance.function.IsFunctionType)
                return null;
            return Singleton.Editor?.CompositeBrowser?.Content?.Level?.Commands?.GetComposite(instance.function);
        }

        private static ToolStripMenuItem Item(string text, string shortcut, EventHandler onClick)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text) { ShortcutKeyDisplayString = shortcut };
            item.Click += onClick;
            return item;
        }

        /* An entry this side owns, done exactly as the viewport's key does it: the packet that key sends,
           built here from the selection as this side holds it - which is what the viewer's selection mirrors -
           and handed to the handler that key's packet lands in. So a paste from the menu is placed and
           selected as Ctrl+V's is, a duplicate makes the same undo step as Ctrl+D's, and a delete asks the
           same question Delete does. */
        private static void RequestAsViewport(PacketEvent request)
        {
            CompositeDisplay display = Singleton.Editor?.CompositeDisplay;
            if (display == null || display.IsDisposed || !display.Populated || display.Composite == null)
                return;

            Packet packet = new Packet(request) { composite = display.Composite.shortGUID.AsUInt32 };

            if (request != PacketEvent.ENTITY_CLIPBOARD_PASTE)
            {
                /* The primary entity is the packet's entity; several selected at once travel in
                   selection_entities, primary first, as Send.GeneratePacket sends them to the viewer. */
                List<Entity> multiSelection = display.EntityDisplay?.MultiSelectedEntities;
                Entity primary = display.EntityDisplay?.Entity
                    ?? (multiSelection != null && multiSelection.Count > 0 ? multiSelection[0] : null);
                if (primary == null)
                    return;

                packet.entity = primary.shortGUID.AsUInt32;
                if (multiSelection != null && multiSelection.Count > 1)
                {
                    foreach (Entity entity in multiSelection)
                        packet.selection_entities.Add(entity.shortGUID.AsUInt32);
                }
            }

            switch (request)
            {
                case PacketEvent.ENTITY_CLIPBOARD_COPY:
                case PacketEvent.ENTITY_CLIPBOARD_PASTE:
                    ViewerClipboardSync.TryApply(packet);
                    break;
                case PacketEvent.ENTITY_DUPLICATE_REQUEST:
                    ViewerEntityDuplicateSync.TryApply(packet);
                    break;
                case PacketEvent.ENTITY_DELETE_REQUEST:
                    ViewerEntitySync.TryApplyDeleteRequest(packet);
                    break;
            }
        }
    }
}
